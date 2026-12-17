# Rencana Kerja dan Realisasi - KampusPay

Proyek Seleksi IT Architecture & Technology (AT), Kelompok 4.
Tema: Tema B (Dompet Digital Kampus)
Tech Stack: .NET 8 Web API, Blazor WebAssembly, Entity Framework Core (SQLite), dan xUnit.

## 1. Pembagian Peran

| Peran | Anggota | Fokus Pekerjaan |
| :--- | :--- | :--- |
| System Architect & Backend Lead | Developer 1 | Perancangan arsitektur, sequence diagram, ERD, backend .NET 8 Web API, EF Core migration, seed data, JWT RBAC, middleware idempotency, transaksi atomik, dan xUnit integration test. |
| Frontend Lead & Technical Writer | Developer 2 | Frontend Blazor WebAssembly (Login, User Dashboard, Admin Dashboard), shared DTO, integrasi REST API dan auto-GUID key, dokumen arsitektur PDF, README, dan video demo. |

## 2. Daftar Task, Rencana, dan Realisasi

| No | Pekerjaan | PIC | Rencana | Realisasi | Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 1.1 | Analisis kebutuhan dan spesifikasi Tema B | D1 | Hari 1 | Hari 1 | Selesai |
| 1.2 | Perancangan arsitektur dan sequence diagram idempotency serta rollback | D1 | Hari 1 | Hari 1 | Selesai |
| 1.3 | Perancangan ERD database (`Users`, `Transactions`, `IdempotencyLogs`) | D1 | Hari 1 | Hari 1 | Selesai |
| 1.4 | Penyusunan Dokumen Arsitektur PDF beserta diagram | D2 | Hari 1 | Hari 1-2 | Selesai |
| 1.5 | Penyusunan Rencana Kerja (`work-plan-v2.md` dan `Work-Plan.pdf`) | D2 | Hari 1 | Hari 1-2 | Selesai |
| 2.1 | Setup solution .NET 8 dengan Clean Architecture | D1 | Hari 2 | Hari 2 | Selesai |
| 2.2 | Konfigurasi EF Core, DbContext, SQL CHECK constraint, dan migration | D1 | Hari 2 | Hari 2 | Selesai |
| 2.3 | Seed data otomatis (1 Admin, 2 Mahasiswa, 3 transaksi awal) | D1 | Hari 2 | Hari 2 | Selesai |
| 2.4 | Autentikasi JWT, RBAC, Swagger, dan Rate Limiting | D1 | Hari 2 | Hari 2 | Selesai |
| 2.5 | Implementasi WalletService, AdminService, dan controller API | D1 | Hari 2 | Hari 2 | Selesai |
| 2.6 | Implementasi IdempotencyMiddleware dan per-key lock | D1 | Hari 2 | Hari 2 | Selesai |
| 2.7 | Implementasi transaksi database eksplisit dan rollback otomatis | D1 | Hari 2 | Hari 2 | Selesai |
| 3.1 | Setup project xUnit integration test (`KampusPay.Tests`) | D1 | Hari 3 | Hari 2 | Selesai |
| 3.2 | Integration test idempotency 2 request paralel (`IdempotencyTests.cs`) | D1 | Hari 3 | Hari 2 | Selesai |
| 3.3 | Integration test rollback dan constraint DB (`AtomicTransactionTests.cs`) | D1 | Hari 3 | Hari 2 | Selesai |
| 4.1 | Setup Blazor WebAssembly, shared DTO, dan styling aplikasi | D2 | Hari 2 | Hari 2 | Selesai |
| 4.2 | Custom AuthStateProvider dan halaman Login (`Login.razor`) | D2 | Hari 3 | Hari 2 | Selesai |
| 4.3 | Halaman User Dashboard (`UserDashboard.razor`) dan auto-GUID key | D2 | Hari 3 | Hari 2 | Selesai |
| 4.4 | Halaman Admin Dashboard (`AdminDashboard.razor`) untuk top up dan rekap | D2 | Hari 3 | Hari 2 | Selesai |
| 4.5 | Pengujian end-to-end frontend Blazor dengan backend API | D1 & D2 | Hari 4 | Hari 2 | Selesai |
| 5.1 | Penyusunan README, pemisahan secret lokal, dan GitHub Actions CI | D2 | Hari 5 | Hari 2 | Selesai |
| 5.2 | Perekaman dan penyelarasan audio video demo (5-10 menit) | D2 | Hari 5 | Hari 2 | Selesai |
| 5.3 | Audit kepatuhan requirement, verifikasi test, dan pengemasan ZIP | D1 & D2 | Hari 5 | Hari 2 | Selesai |

## 3. Ringkasan Jadwal (Rencana vs Realisasi)

| Fase Pekerjaan | Rencana | Realisasi | Keterangan |
| :--- | :--- | :--- | :--- |
| Desain Arsitektur, ERD, dan Dokumen | Hari 1 | Hari 1-2 | Disempurnakan pada Hari 2 agar sinkron dengan implementasi akhir |
| Backend .NET 8, EF Core, Idempotency, dan Rollback | Hari 2 | Hari 2 | Sesuai rencana |
| Automated Integration Test xUnit (12 Test) | Hari 3 | Hari 2 | Selesai lebih cepat, seluruh 12 test lulus |
| Frontend Blazor WebAssembly dan UI | Hari 2-3 | Hari 2 | Selesai lebih cepat, termasuk perbaikan tampilan |
| Pengujian End-to-End, Audit Secret, README, dan CI | Hari 4-5 | Hari 2 | Diverifikasi langsung di browser dan lewat ekstrak ZIP bersih |
| Video Demo Skenario (05:36) | Hari 5 | Hari 2 | Selesai direkam dan disinkronkan dengan narasi audio |

## 4. Evaluasi Singkat

Pengerjaan seluruh komponen inti, pengujian otomatis, perbaikan tampilan, dokumentasi, hingga video demo berhasil diselesaikan lebih cepat dari estimasi awal 5 hari. Pemisahan kontrak data lewat `KampusPay.Shared` membantu menjaga integrasi antara backend dan frontend tetap konsisten tanpa banyak penyesuaian ulang.
