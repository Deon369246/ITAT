# Rencana Kerja & Realisasi Tracking Task (Work Plan) — KampusPay

**Proyek Seleksi IT Architecture & Technology (AT)**  
**Tema:** Tema B (Dompet Digital Kampus)  
**Tech Stack:** Full-Stack C# (.NET 8 Web API + Blazor WebAssembly + EF Core SQLite + xUnit)  
**Alokasi Tim:** 2 Orang (Developer 1 & Developer 2)

---

## 1. Pembagian Peran & Penanggung Jawab

| Peran | Penanggung Jawab | Tanggung Jawab Utama |
| :--- | :--- | :--- |
| **System Architect & Backend Lead** | **Developer 1** | • Merancang Arsitektur Terdekopel, Sequence Diagram, & ERD Database.<br/>• Mengembangkan Backend .NET 8 Web API, EF Core Migrations, Seed Data, JWT RBAC, & Rate Limiting.<br/>• Mengimplementasikan `IdempotencyMiddleware` + Per-Key Lock & Atomic DB Transactions.<br/>• Menulis Automated Integration Tests dengan xUnit. |
| **Frontend Lead & Technical Writer** | **Developer 2** | • Mengembangkan Frontend Blazor WebAssembly (`Login`, `UserDashboard`, `AdminDashboard`) + Shared DTOs.<br/>• Mengelola Integrasi REST API via `HttpClient` & Auto-generate GUID `Idempotency-Key`.<br/>• Menyusun `Architecture-Document.pdf`, `Work-Plan.pdf`, dan `README.md`.<br/>• Menyiapkan & merekam Video Demo Skenario (5–10 menit). |

---

## 2. Daftar Task, Rencana, dan Realisasi Waktu

| Kode | Task / Pekerjaan | PIC | Rencana | Realisasi | Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 1.1 | Analisis kebutuhan & spesifikasi Tema B | D1 | Hari 1 | Hari 1 | `[x]` Selesai |
| 1.2 | Perancangan Arsitektur, Sequence Diagram Idempotency & Rollback | D1 | Hari 1 | Hari 1 | `[x]` Selesai |
| 1.3 | Perancangan skema database / ERD (`Users`, `Transactions`, `IdempotencyLogs`) | D1 | Hari 1 | Hari 1 | `[x]` Selesai |
| 1.4 | Penyusunan awal Dokumen Arsitektur & pembaruan diagram vektor (`Architecture-Document.pdf`) | D2 | Hari 1 | Hari 1–2 | `[x]` Selesai |
| 1.5 | Penyusunan Rencana Kerja (`work-plan-v2.md` & `Work-Plan.pdf`) | D2 | Hari 1 | Hari 1–2 | `[x]` Selesai |
| 2.1 | Setup solution `.NET 8` Clean Architecture (`Shared`, `Domain`, `Application`, `Infrastructure`, `Api`) | D1 | Hari 2 | Hari 2 | `[x]` Selesai |
| 2.2 | Konfigurasi EF Core, `KampusPayDbContext`, SQL `CHECK` constraint, & Migration `InitialCreate` | D1 | Hari 2 | Hari 2 | `[x]` Selesai |
| 2.3 | Penyiapan Seed Data otomatis (1 Admin, 2 Mahasiswa, 3 transaksi awal) via `appsettings.Local.json` | D1 | Hari 2 | Hari 2 | `[x]` Selesai |
| 2.4 | Implementasi Autentikasi JWT, RBAC (`Admin`/`Student`), Swagger, & Rate Limiting | D1 | Hari 2 | Hari 2 | `[x]` Selesai |
| 2.5 | Implementasi `WalletService`, `AdminService`, `WalletController`, `AdminController` | D1 | Hari 2 | Hari 2 | `[x]` Selesai |
| 2.6 | Implementasi `IdempotencyMiddleware` + `InMemoryIdempotencyKeyLockProvider` | D1 | Hari 2 | Hari 2 | `[x]` Selesai |
| 2.7 | Implementasi EF Core `BeginTransactionAsync` & `RollbackAsync` otomatis | D1 | Hari 2 | Hari 2 | `[x]` Selesai |
| 3.1 | Setup proyek xUnit Integration Tests (`KampusPay.Tests` + `WebApplicationFactory`) | D1 | Hari 3 | Hari 2 | `[x]` Selesai (Lebih cepat) |
| 3.2 | Integration Test Idempotency — 2 request paralel key sama (`IdempotencyTests.cs`) | D1 | Hari 3 | Hari 2 | `[x]` Selesai (Lebih cepat) |
| 3.3 | Integration Test Atomic Rollback — simulasi error tengah jalan & constraint (`AtomicTransactionTests.cs`) | D1 | Hari 3 | Hari 2 | `[x]` Selesai (Lebih cepat) |
| 4.1 | Setup Blazor WebAssembly + Shared DTOs + Desain UI Fintech Profesional | D2 | Hari 2 | Hari 2 | `[x]` Selesai |
| 4.2 | Implementasi `CustomAuthStateProvider`, `AuthHeaderHandler`, & `Login.razor` | D2 | Hari 3 | Hari 2 | `[x]` Selesai (Lebih cepat) |
| 4.3 | Implementasi `UserDashboard.razor` (auto GUID `Idempotency-Key` & simulasi klik 2x) | D2 | Hari 3 | Hari 2 | `[x]` Selesai (Lebih cepat) |
| 4.4 | Implementasi `AdminDashboard.razor` (Top Up + proyeksi saldo + filter rekap transaksi) | D2 | Hari 3 | Hari 2 | `[x]` Selesai (Lebih cepat) |
| 4.5 | End-to-End Integration Testing Frontend Blazor ↔ Backend API di browser | D1 & D2 | Hari 4 | Hari 2 | `[x]` Selesai (Lebih cepat) |
| 5.1 | Penyusunan `README.md`, pemisahan secret (`appsettings.Local.json`), & GitHub Actions CI | D2 | Hari 5 | Hari 2 | `[x]` Selesai (Lebih cepat) |
| 5.2 | Perekaman & editing Video Demo Skenario (5–10 menit) | D2 | Hari 5 | Hari 3–5 | `[ ]` Siap Direkam *(skrip siap di `README.md`)* |
| 5.3 | Audit kepatuhan soal, verifikasi build/test bersih, & final packaging ZIP | D1 & D2 | Hari 5 | Hari 2 | `[x]` Selesai |

---

## 3. Gantt Chart: Rencana (`R`) vs Realisasi (`A`)

```text
+--------------------------------------------+-------+-------+-------+-------+-------+
| Kegiatan                                   | Hari 1| Hari 2| Hari 3| Hari 4| Hari 5|
+--------------------------------------------+-------+-------+-------+-------+-------+
| 1. Desain Arsitektur, ERD & Dokumen        |       |       |       |       |       |
|    Rencana (R)                             |  ###  |       |       |       |       |
|    Realisasi (A)                           |  ===  |  ===  |       |       |       |
+--------------------------------------------+-------+-------+-------+-------+-------+
| 2. Backend .NET 8, EF Core, Idempotency/Tx |       |       |       |       |       |
|    Rencana (R)                             |       |  ###  |       |       |       |
|    Realisasi (A)                           |       |  ===  |       |       |       |
+--------------------------------------------+-------+-------+-------+-------+-------+
| 3. Automated xUnit Integration Tests (12)  |       |       |       |       |       |
|    Rencana (R)                             |       |       |  ###  |       |       |
|    Realisasi (A)                           |       |  ===  |       |       |       |
+--------------------------------------------+-------+-------+-------+-------+-------+
| 4. Frontend Blazor WASM & Redesign UI      |       |       |       |       |       |
|    Rencana (R)                             |       |  ###  |  ###  |       |       |
|    Realisasi (A)                           |       |  ===  |       |       |       |
+--------------------------------------------+-------+-------+-------+-------+-------+
| 5. E2E Testing, Audit Secret, README & CI  |       |       |       |       |       |
|    Rencana (R)                             |       |       |       |  ###  |  ###  |
|    Realisasi (A)                           |       |  ===  |       |       |       |
+--------------------------------------------+-------+-------+-------+-------+-------+
| 6. Perekaman Video Demo (5-10 Menit)       |       |       |       |       |       |
|    Rencana (R)                             |       |       |       |       |  ###  |
|    Realisasi (A)                           |       |       |  ...  |  ...  |  ...  |
+--------------------------------------------+-------+-------+-------+-------+-------+
Keterangan: ### = Rencana (Planned), === = Realisasi Selesai (Actual), ... = Siap Direkam
```

---

## 4. Ringkasan Evaluasi Realisasi

- **Percepatan Jadwal:** Implementasi backend, automated integration testing (12/12 test), frontend Blazor WASM (termasuk penyempurnaan visual UI), pemisahan konfigurasi secret, serta pembaruan dokumen arsitektur selesai lebih cepat dari jadwal awal 5 hari (selesai pada Hari ke-2), menyisakan ruang aman di Hari 3–5 untuk perekaman video demo dan pengujian akhir paket ZIP.
- **Kualitas & Verifikasi:** Build solusi lulus 0 error / 0 warning, 12/12 xUnit tests lulus pada database SQLite nyata dengan migrasi EF Core, dan seluruh skenario UI diverifikasi end-to-end di browser.
