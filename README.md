# KampusPay - Dompet Digital Kampus

Proyek Seleksi IT Architecture & Technology (AT), Tema B: Dompet Digital Kampus.
Aplikasi web dompet digital kampus ini dibangun menggunakan .NET 8 Web API di sisi backend, Blazor WebAssembly di sisi frontend, dan SQLite dengan Entity Framework Core sebagai database.

## Dokumen Pendukung

- `Architecture-Document.pdf`: diagram arsitektur, alur aplikasi (sequence diagram), ERD database, daftar endpoint, alasan pemilihan teknologi, keterbatasan solusi, dan rencana skala 100x.
- `Work-Plan.pdf` dan `work-plan-v2.md`: pembagian tugas, jadwal rencana, dan realisasi pengerjaan.

## Fitur dan Penanganan Kasus Khusus

1. **Arsitektur terpisah (Decoupled)**
   Frontend (`KampusPay.Client`) dan backend (`KampusPay.Api`) berjalan pada port berbeda dan berkomunikasi melalui REST API JSON. Keduanya menggunakan DTO yang sama dari project `KampusPay.Shared`.

2. **Pencegahan potongan ganda (Idempotency)**
   Setiap permintaan transfer (`POST /api/wallet/transfer`) wajib membawa header `Idempotency-Key` berupa GUID yang dibuat otomatis di frontend. Jika tombol bayar tertekan dua kali secara bersamaan dengan key yang sama, `IdempotencyMiddleware` dan lock per-key memastikan transaksi hanya diproses satu kali. Permintaan kedua langsung menerima hasil yang tersimpan di tabel `IdempotencyLogs` tanpa memotong saldo ulang.

3. **Transaksi atomik dan rollback otomatis**
   Pemotongan saldo pengirim, penambahan saldo penerima, pencatatan riwayat `Transactions`, dan penyimpanan `IdempotencyLogs` dijalankan dalam satu transaksi database (`BeginTransactionAsync`). Jika terjadi kegagalan di tengah proses, `RollbackAsync` membatalkan seluruh perubahan agar saldo tidak hilang. Di level database juga dipasang constraint `CHECK ("Balance" >= 0)` sehingga saldo tidak mungkin minus.

4. **Keamanan dan pembatasan akses**
   Login menggunakan JWT Bearer dengan pemisahan role `Admin` dan `Student`. Pengguna biasa tidak dapat mengakses endpoint admin (ditolak dengan HTTP 403). Backend juga dilengkapi rate limiting bawaan .NET 8 dan workflow CI di `.github/workflows/ci.yml`.

## Struktur Folder

```text
ITAT/
├── Architecture-Document.pdf
├── Work-Plan.pdf
├── work-plan-v2.md
├── KampusPay.sln
├── dotnet-tools.json
├── .github/workflows/ci.yml
├── src/
│   ├── KampusPay.Shared/          DTO dan konstanta bersama
│   ├── KampusPay.Domain/          Entitas database dan exception
│   ├── KampusPay.Application/     Service autentikasi, dompet, dan admin
│   ├── KampusPay.Infrastructure/  EF Core DbContext, migration, seeder, JWT, lock
│   ├── KampusPay.Api/             Web API, controller, middleware, Swagger
│   └── KampusPay.Client/          Frontend Blazor WebAssembly
└── tests/
    └── KampusPay.Tests/           12 integration test xUnit
```

## Prasyarat

- .NET 8 SDK (versi 8.0 atau lebih baru yang memiliki runtime .NET 8)
- Browser modern (Chrome, Edge, atau Firefox)

Cek instalasi .NET:

```bash
dotnet --info
```

## Konfigurasi Secret Lokal

Sesuai aturan proyek, secret JWT dan password seed tidak di-commit ke Git.

- Jika Anda menjalankan dari file ZIP `ITAT_KELOMPOK4.zip`, file konfigurasi lokal sudah tersedia di dalamnya sehingga aplikasi bisa langsung dijalankan.
- Jika Anda clone langsung dari GitHub, salin file contoh berikut terlebih dahulu lalu isi nilai secret dan passwordnya:

```bash
cp src/KampusPay.Api/appsettings.Local.example.json src/KampusPay.Api/appsettings.Local.json
cp src/KampusPay.Client/wwwroot/appsettings.Local.example.json src/KampusPay.Client/wwwroot/appsettings.Local.json
```

Konfigurasi juga bisa diberikan lewat environment variable `Jwt__SigningKey`, `SeedData__AdminPassword`, dan `SeedData__StudentPassword`.

## Cara Menjalankan Aplikasi

Database SQLite (`kampuspay.db`) akan otomatis dibuat, dimigrasi, dan diisi seed data saat backend pertama kali dijalankan.

1. Jalankan backend API di terminal pertama:

```bash
dotnet run --project src/KampusPay.Api --urls http://localhost:5150
```

API aktif di `http://localhost:5150` dan dokumentasi Swagger di `http://localhost:5150/swagger`.

2. Jalankan frontend Blazor di terminal kedua:

```bash
dotnet run --project src/KampusPay.Client --urls http://localhost:5250
```

Aplikasi web dapat dibuka di `http://localhost:5250`.

## Akun Demo (Seed Data)

| Role | Nama | Email | Saldo Awal | Password |
| :--- | :--- | :--- | ---: | :--- |
| Admin | Admin Keuangan Kampus | `admin@kampuspay.ac.id` | Rp 0 | Lihat `SeedData:AdminPassword` di `appsettings.Local.json` |
| Mahasiswa | Budi Santoso | `budi@mahasiswa.ac.id` | Rp 150.000 | Lihat `SeedData:StudentPassword` di `appsettings.Local.json` |
| Mahasiswa | Siti Aminah | `siti@mahasiswa.ac.id` | Rp 75.000 | Lihat `SeedData:StudentPassword` di `appsettings.Local.json` |

Pada versi ZIP, halaman login juga menyediakan tombol pilih cepat untuk ketiga akun di atas.

## Daftar Endpoint API

Dokumentasi lengkap dan uji coba endpoint tersedia di `http://localhost:5150/swagger`.

| Endpoint | Method | Akses | Kegunaan |
| :--- | :--- | :--- | :--- |
| `/api/auth/login` | POST | Public | Login dan mendapatkan token JWT |
| `/api/wallet/profile` | GET | Bearer JWT | Melihat profil dan saldo akun |
| `/api/wallet/recipients` | GET | Bearer JWT | Daftar akun mahasiswa tujuan transfer |
| `/api/wallet/transactions` | GET | Bearer JWT | Riwayat transaksi pengguna |
| `/api/wallet/transfer` | POST | Bearer JWT + `Idempotency-Key` | Transfer saldo dengan jaminan idempotensi |
| `/api/admin/topup` | POST | Admin JWT | Mengisi saldo akun mahasiswa |
| `/api/admin/transactions` | GET | Admin JWT | Melihat seluruh transaksi di sistem |
| `/api/admin/users` | GET | Admin JWT | Melihat daftar akun dan saldo terkini |

## Menjalankan Automated Test

Pengujian integrasi menggunakan xUnit dan `WebApplicationFactory` dengan database SQLite terisolasi dan kredensial sementara per test, sehingga dapat langsung dijalankan tanpa setup tambahan:

```bash
dotnet test KampusPay.sln --logger "console;verbosity=normal"
```

Ringkasan 12 test yang dijalankan:
- `IdempotencyTests.cs` (5 test): dua request paralel dengan key sama hanya memotong saldo sekali, retry sekuensial, penolakan tanpa key (400), dua key berbeda diproses terpisah, dan penolakan konflik key lintas akun (409).
- `AtomicTransactionTests.cs` (3 test): simulasi error setelah saldo pengirim terdebit lalu di-rollback utuh, penolakan saldo tidak cukup (400), dan pengujian constraint SQL `CHECK ("Balance" >= 0)`.
- `AuthAndWalletFlowTests.cs` (4 test): login gagal (401), akses tanpa token (401), mahasiswa ditolak mengakses endpoint admin (403), serta alur top up admin dan pembaruan saldo mahasiswa.
