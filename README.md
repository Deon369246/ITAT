# KampusPay — Dompet Digital Kampus (Full-Stack C#)

**Proyek Seleksi IT Architecture & Technology (AT) — Tema B: Dompet Digital Kampus**  
Full-Stack C# menggunakan **.NET 8 Web API**, **Blazor WebAssembly (C# & HTML)**, **Entity Framework Core (SQLite Relational ACID)**, **Rate Limiting**, **GitHub Actions CI**, dan **xUnit Integration Tests**.

---

## Dokumen Proyek

- **Dokumen Arsitektur Sistem (PDF):** [`Architecture-Document.pdf`](./Architecture-Document.pdf) — berisi diagram arsitektur, sequence diagram seluruh alur (termasuk klik 2x paralel & rollback tengah transaksi), visual ERD, daftar API, alasan tech stack, serta analisis keterbatasan & rencana skala 100x.
- **Rencana Kerja & Realisasi:** [`Work-Plan.pdf`](./Work-Plan.pdf) / [`work-plan-v2.md`](./work-plan-v2.md) — pembagian peran, daftar task, perbandingan rencana vs realisasi waktu, dan Gantt chart.

---

## Fitur & Jaminan Arsitektur Utama

1. **Arsitektur Terdekopel (Decoupled Client-Server + Clean Architecture)**
   - Frontend Blazor WebAssembly (`KampusPay.Client`) dan Backend .NET 8 Web API (`KampusPay.Api`) terpisah penuh dan berkomunikasi murni melalui REST API JSON menggunakan shared DTOs (`KampusPay.Shared`).
2. **Penanganan Kasus Khusus #1 — Idempotency (`Idempotency-Key` + Per-Key Lock)**
   - Setiap `POST /api/wallet/transfer` wajib menyertakan header `Idempotency-Key` (GUID otomatis dari frontend).
   - `IdempotencyMiddleware` + `InMemoryIdempotencyKeyLockProvider` menyinkronkan request paralel dengan key sama sehingga saldo hanya dipotong **1 kali** dan request kedua menerima respon cache identik (`X-Idempotency-Replayed: true`) dari tabel `IdempotencyLogs`.
3. **Penanganan Kasus Khusus #2 — Atomic DB Transaction & Automatic Rollback (ACID)**
   - Debit pengirim, kredit penerima, pencatatan `Transactions`, dan penyimpanan `IdempotencyLogs` dieksekusi dalam satu `BeginTransactionAsync()`. Jika gagal di tengah jalan, `RollbackAsync()` membatalkan seluruh perubahan secara otomatis.
   - Database menegakkan `CHECK ("Balance" >= 0)` pada `Users`, `CHECK ("Amount" > 0)` pada `Transactions`, serta `UNIQUE` pada `Users.Email`.
4. **Keamanan, RBAC & Bonus**
   - Autentikasi JWT Bearer + Role-Based Authorization (`Admin` vs `Student`).
   - Tidak ada password maupun secret key yang di-commit ke Git (menggunakan `appsettings.Local.json` yang masuk `.gitignore`).
   - Built-in **.NET 8 Rate Limiting** (`429 Too Many Requests`) & **GitHub Actions CI** (`.github/workflows/ci.yml`).

---

## Struktur Proyek

```text
ITAT/
├── Architecture-Document.pdf             # Dokumen Arsitektur (Diagram, Sequence, ERD, Skala 100x)
├── Work-Plan.pdf                         # Rencana Kerja & Realisasi (PDF)
├── work-plan-v2.md                       # Rencana Kerja & Realisasi (Markdown)
├── KampusPay.sln                         # Solution .NET 8
├── dotnet-tools.json                     # Local tool manifest (dotnet-ef 8.0.11)
├── .github/workflows/ci.yml              # CI Build & Test otomatis (.NET 8)
├── src/
│   ├── KampusPay.Shared/                 # Shared DTOs & Constants (Backend + Blazor)
│   ├── KampusPay.Domain/                 # Entities (User, Transaction, IdempotencyLog) & Exceptions
│   ├── KampusPay.Application/            # Interfaces & Services (Auth, Wallet, Admin)
│   ├── KampusPay.Infrastructure/         # EF Core DbContext, Migrations, DbSeeder, JWT, LockProvider
│   ├── KampusPay.Api/                    # .NET 8 Web API, Controllers, IdempotencyMiddleware, Swagger
│   └── KampusPay.Client/                 # Blazor WebAssembly UI (Login, UserDashboard, AdminDashboard)
└── tests/
    └── KampusPay.Tests/                  # xUnit Integration Tests (12 Tests)
```

---

## Prasyarat

- **.NET 8 SDK** (`8.0.x`) atau lebih baru dengan runtime .NET 8 terpasang.
- Browser modern (Chrome, Edge, Firefox, atau Safari).

Verifikasi SDK:

```bash
dotnet --info
```

---

## Konfigurasi Secret Lokal (Sebelum Menjalankan)

Sesuai aturan keamanan repository, secret JWT dan password seed **tidak di-commit ke Git**.

- **Jika menjalankan dari File ZIP Penyerahan:** file `appsettings.Local.json` sudah disertakan di dalam ZIP — Anda dapat langsung ke langkah **Cara Menjalankan Aplikasi**.
- **Jika clone langsung dari GitHub:** salin kedua file template berikut lalu isi secret & password pilihan Anda:

```bash
# 1. Konfigurasi Backend (Jwt:SigningKey minimal 32 karakter & password seed)
cp src/KampusPay.Api/appsettings.Local.example.json src/KampusPay.Api/appsettings.Local.json

# 2. (Opsional) Preset tombol cepat akun uji pada halaman Login Blazor
cp src/KampusPay.Client/wwwroot/appsettings.Local.example.json src/KampusPay.Client/wwwroot/appsettings.Local.json
```

*(Alternatif: Anda juga dapat menyetel environment variable `Jwt__SigningKey`, `SeedData__AdminPassword`, dan `SeedData__StudentPassword`.)*

---

## Cara Menjalankan Aplikasi

Database SQLite (`kampuspay.db`) akan otomatis dibuat, dimigrasi (`InitialCreate`), dan diisi **Seed Data** saat Backend API pertama kali dijalankan.

### 1. Jalankan Backend (.NET 8 Web API)

```bash
dotnet run --project src/KampusPay.Api --urls http://localhost:5150
```

- **Base URL API:** `http://localhost:5150`
- **Dokumentasi API (Swagger UI):** `http://localhost:5150/swagger` *(aktif secara default)*

### 2. Jalankan Frontend (Blazor WebAssembly)

Buka terminal kedua di folder root proyek:

```bash
dotnet run --project src/KampusPay.Client --urls http://localhost:5250
```

- **URL Aplikasi Web:** `http://localhost:5250`

---

## Akun Uji (Seed Data Otomatis)

Saat database kosong, `DbSeeder` menyiapkan 1 Admin, 2 pengguna biasa (Mahasiswa), dan 3 transaksi contoh:

| Peran | Nama | Email | Saldo Awal | Sumber Password |
| :--- | :--- | :--- | ---: | :--- |
| **Admin** | Admin Keuangan Kampus | `admin@kampuspay.ac.id` | Rp 0 | `SeedData:AdminPassword` di `appsettings.Local.json` |
| **Mahasiswa** | Budi Santoso | `budi@mahasiswa.ac.id` | Rp 150.000 | `SeedData:StudentPassword` di `appsettings.Local.json` |
| **Mahasiswa** | Siti Aminah | `siti@mahasiswa.ac.id` | Rp 75.000 | `SeedData:StudentPassword` di `appsettings.Local.json` |

*(Jika `src/KampusPay.Client/wwwroot/appsettings.Local.json` tersedia—seperti pada paket ZIP—halaman `/login` menampilkan tombol satu klik untuk langsung mengisi form ketiga akun tersebut.)*

---

## Daftar API Endpoints

Dokumentasi interaktif lengkap tersedia di **`http://localhost:5150/swagger`**.

| Endpoint | Method | Auth & Header | Deskripsi |
| :--- | :--- | :--- | :--- |
| `/api/auth/login` | `POST` | Public | Login dan mendapatkan JWT Bearer token |
| `/api/wallet/profile` | `GET` | Bearer JWT | Profil dan saldo aktif pengguna |
| `/api/wallet/recipients` | `GET` | Bearer JWT | Daftar mahasiswa tujuan transfer |
| `/api/wallet/transactions` | `GET` | Bearer JWT | Riwayat transaksi pengguna |
| `/api/wallet/transfer` | `POST` | Bearer JWT + `Idempotency-Key` | Transfer saldo idempoten & atomik |
| `/api/admin/topup` | `POST` | Admin JWT | Top up saldo ke akun mahasiswa |
| `/api/admin/transactions` | `GET` | Admin JWT | Rekap seluruh transaksi sistem |
| `/api/admin/users` | `GET` | Admin JWT | Daftar seluruh akun & posisi saldo |

---

## Menjalankan Automated Integration Tests (xUnit)

Seluruh test menggunakan kredensial ephemeral yang di-generate per test run dan database SQLite terisolasi (tidak memerlukan `appsettings.Local.json`):

```bash
dotnet test KampusPay.sln --logger "console;verbosity=normal"
```

### Cakupan 12 Integration Tests
- **`IdempotencyTests.cs` (5 tests):** 2 request transfer paralel key sama (saldo terpotong 1x, `TxNumber` identik, 1 fresh & 1 replayed), retry sekuensial, header key kosong (`400`), key berbeda diproses terpisah, dan konflik key lintas user (`409`).
- **`AtomicTransactionTests.cs` (3 tests):** Simulasi kegagalan tengah transaksi setelah sender terdebit (`ITransferFailureHook`) + verifikasi `RollbackAsync()` & retry sukses, saldo tidak cukup (`400`), dan pengujian langsung SQL `CHECK ("Balance" >= 0)` (`DbUpdateException`).
- **`AuthAndWalletFlowTests.cs` (4 tests):** Validasi login gagal (`401`), akses tanpa token (`401`), RBAC mahasiswa ke endpoint admin (`403`), serta alur penuh Admin Top Up & sinkronisasi saldo/riwayat mahasiswa.

---

## Panduan Skenario Video Demo (5–10 Menit)

1. **Arsitektur & Keamanan (1–2 menit):** Tunjukkan `Architecture-Document.pdf` (diagram arsitektur, sequence diagram, ERD), struktur Clean Architecture, dan pemisahan secret via `appsettings.Local.json`.
2. **Pembuktian Automated Tests (1–2 menit):** Jalankan `dotnet test KampusPay.sln` dan sorot 12/12 test lulus (`IdempotencyTests` & `AtomicTransactionTests`).
3. **Demo Mahasiswa & Kasus Khusus Klik 2x (2–3 menit):** Login sebagai **Budi Santoso** di `http://localhost:5250`, tunjukkan saldo awal `Rp 150.000` dan GUID `Idempotency-Key`, lalu klik **Simulasi Klik 2x Paralel** → tunjukkan kedua request mengembalikan `TxNumber` identik (1 Fresh, 1 Replayed) dan saldo hanya terpotong 1 kali.
4. **Demo Admin Top Up & Rekap (2 menit):** Logout dan login sebagai **Admin Keuangan**, lakukan Top Up ke **Siti Aminah**, tunjukkan proyeksi saldo & pembaruan real-time pada tabel **Rekap Transaksi Sistem** serta filter `Top Up` / `Transfer`.
