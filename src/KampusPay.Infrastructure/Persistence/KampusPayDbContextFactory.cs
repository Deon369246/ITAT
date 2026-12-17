using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KampusPay.Infrastructure.Persistence;

public sealed class KampusPayDbContextFactory : IDesignTimeDbContextFactory<KampusPayDbContext>
{
    public KampusPayDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<KampusPayDbContext>();
        optionsBuilder.UseSqlite("Data Source=kampuspay.db");
        return new KampusPayDbContext(optionsBuilder.Options);
    }
}
