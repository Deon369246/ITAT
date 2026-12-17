using System.Collections.Concurrent;
using KampusPay.Application.Interfaces;

namespace KampusPay.Infrastructure.Concurrency;

/// <summary>
/// Serializes concurrent requests carrying the exact same Idempotency-Key so that
/// rapid double-clicks (2x parallel requests) execute the transfer once and replay
/// the persisted response to the second caller.
/// </summary>
public sealed class InMemoryIdempotencyKeyLockProvider : IIdempotencyKeyLockProvider
{
    private sealed class RefCountedSemaphore
    {
        public SemaphoreSlim Semaphore { get; } = new(1, 1);
        public int RefCount;
    }

    private sealed class Releaser : IDisposable
    {
        private readonly InMemoryIdempotencyKeyLockProvider _owner;
        private readonly string _key;
        private readonly RefCountedSemaphore _entry;
        private int _disposed;

        public Releaser(InMemoryIdempotencyKeyLockProvider owner, string key, RefCountedSemaphore entry)
        {
            _owner = owner;
            _key = key;
            _entry = entry;
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 1)
            {
                return;
            }

            _entry.Semaphore.Release();
            _owner.ReleaseEntry(_key, _entry);
        }
    }

    private readonly ConcurrentDictionary<string, RefCountedSemaphore> _locks = new(StringComparer.Ordinal);
    private readonly object _gate = new();

    public async Task<IDisposable> AcquireLockAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        RefCountedSemaphore entry;
        lock (_gate)
        {
            entry = _locks.GetOrAdd(idempotencyKey, static _ => new RefCountedSemaphore());
            entry.RefCount++;
        }

        try
        {
            await entry.Semaphore.WaitAsync(cancellationToken);
            return new Releaser(this, idempotencyKey, entry);
        }
        catch
        {
            ReleaseEntry(idempotencyKey, entry);
            throw;
        }
    }

    private void ReleaseEntry(string key, RefCountedSemaphore entry)
    {
        lock (_gate)
        {
            entry.RefCount--;
            if (entry.RefCount <= 0)
            {
                _locks.TryRemove(new KeyValuePair<string, RefCountedSemaphore>(key, entry));
                entry.Semaphore.Dispose();
            }
        }
    }
}
