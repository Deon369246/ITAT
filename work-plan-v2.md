# Rencana Kerja & Tracking Task (Work Plan) - KampusPay (Tim 2 Orang)

**Proyek Seleksi IT Architecture & Technology (AT)**  
**Tema:** Tema B (Dompet Digital Kampus)  
**Tech Stack:** Full-Stack C# (.NET 8 Web API Backend + Blazor WebAssembly C# & HTML Frontend), SQL Database (EF Core)  
**Alokasi Tim:** 2 Orang (Developer 1 & Developer 2)

---

## 1. Pembagian Peran & Penanggung Jawab (Team Roles)

| Peran | Anggota Tim | Tanggung Jawab Utama |
| :--- | :--- | :--- |
| **System Architect & Backend Lead** | **Developer 1** | • Merancang Arsitektur Terdekopel & ERD Database.<br/>• Mengembangkan Backend .NET 8 Web API & EF Core Repository.<br/>• Mengimplementasikan Middleware Idempotency & DB Transactions.<br/>• Menulis Automated Integration Tests dengan xUnit. |
| **Frontend Lead & Technical Writer** | **Developer 2** | • Mengembangkan Frontend Blazor WebAssembly (C# + HTML/Razor Components).<br/>• Mengelola Integrasi REST API via `HttpClient` & Auto-generate GUID Idempotency Key.<br/>• Menyusun Dokumen Arsitektur PDF & README.md.<br/>• Menyiapkan & merekam Video Demo Skenario. |

---

## 2. Rincian Task Breakdown Berdasarkan Anggota Tim

### **Developer 1 (Backend & System Architecture)**
- [x] **Task 1.1 (D1):** Analisis Kebutuhan & Spesifikasi Soal Tema B. *(Status: Selesai)*
- [x] **Task 1.2 (D1):** Merancang High-Level Architecture, Sequence Diagram Idempotency & DB Transaction. *(Status: Selesai)*
- [x] **Task 1.3 (D1):** Merancang Skema Database / ERD (`Users`, `Transactions`, `IdempotencyLogs`). *(Status: Selesai)*
- [ ] **Task 2.1 (D1):** Setup Project .NET 8 Web API & Clean Architecture Structure. *(Status: Pending)*
- [ ] **Task 2.2 (D1):** Konfigurasi Entity Framework Core, DbContext, & Database Migration. *(Status: Pending)*
- [ ] **Task 2.3 (D1):** Penyiapan Seed Data Wajib (1 Admin, 2 Pengguna Biasa, Data Contoh). *(Status: Pending)*
- [ ] **Task 2.4 (D1):** Implementasi Autentikasi JWT & Role-Based Authorization Controller. *(Status: Pending)*
- [ ] **Task 2.5 (D1):** Implementasi Wallet Service Layer & Controller (`WalletController`, `AdminController`). *(Status: Pending)*
- [ ] **Task 2.6 (D1):** Implementasi Middleware Idempotency-Key untuk penanganan klik 2x. *(Status: Pending)*
- [ ] **Task 2.7 (D1):** Implementasi EF Core Atomic Database Transaction & Rollback Otomatis. *(Status: Pending)*
- [ ] **Task 3.1 (D1):** Setup Project xUnit Integration Tests (`KampusPay.Tests`). *(Status: Pending)*
- [ ] **Task 3.2 (D1):** Tulis Integration Test Idempotency (Request paralel 2x dengan key sama). *(Status: Pending)*
- [ ] **Task 3.3 (D1):** Tulis Integration Test Atomic Rollback (Simulasi error di tengah jalan). *(Status: Pending)*

### **Developer 2 (Frontend Blazor WASM & Documentation)**
- [x] **Task 1.4 (D2):** Menyusun Dokumen Arsitektur PDF (`Architecture-Document.pdf`). *(Status: Selesai)*
- [x] **Task 1.5 (D2):** Menyusun Rencana Kerja Tim (`work-plan-v2.md`). *(Status: Selesai)*
- [ ] **Task 4.1 (D2):** Setup Project Blazor WASM + Shared DTO Class Library + Styling. *(Status: Pending)*
- [ ] **Task 4.2 (D2):** Buat Custom Auth State Provider & Halaman Login (`Login.razor`). *(Status: Pending)*
- [ ] **Task 4.3 (D2):** Buat Halaman User Dashboard (`UserDashboard.razor`) + Auto-generate GUID Idempotency Key. *(Status: Pending)*
- [ ] **Task 4.4 (D2):** Buat Halaman Admin Dashboard (`AdminDashboard.razor`) (Top Up & Rekap Transaksi). *(Status: Pending)*
- [ ] **Task 4.5 (D2):** Integration Testing Frontend Blazor dengan Backend REST API. *(Status: Pending)*
- [ ] **Task 5.1 (D2):** Menyusun Panduan Setup & Eksekusi di `README.md`. *(Status: Pending)*
- [ ] **Task 5.2 (D2):** Perekaman & Editing Video Demo Skenario (5–10 menit). *(Status: Pending)*
- [ ] **Task 5.3 (D2):** Final Packaging & Verifikasi Seluruh Penyerahan Proyek. *(Status: Pending)*

---

## 3. Matriks Pembagian Kerja & Jadwal Paralel (Gantt Chart 2 Orang)

```text
+----------------------------------------+-------+-------+-------+-------+-------+
| Task / Kegiatan                        | Hari 1| Hari 2| Hari 3| Hari 4| Hari 5|
+----------------------------------------+-------+-------+-------+-------+-------+
| DEVELOPER 1 (Backend & System)         |       |       |       |       |       |
|  - Desain Arsitektur & ERD DB          | R [x] |       |       |       |       |
|  - Backend .NET 8 API & EF Core        |       | R [ ] |       |       |       |
|  - Middleware Idempotency & Tx         |       | R [ ] |       |       |       |
|  - Automated Testing (xUnit)           |       |       | R [ ] |       |       |
|  - End-to-End Integration Test         |       |       |       | R [ ] |       |
|  - Code Review & Final Audit           |       |       |       |       | R [ ] |
+----------------------------------------+-------+-------+-------+-------+-------+
| DEVELOPER 2 (Frontend & Docs)          |       |       |       |       |       |
|  - Dokumen Arsitektur PDF & Workplan   | R [x] |       |       |       |       |
|  - Setup Blazor WASM & Shared DTOs     |       | R [ ] |       |       |       |
|  - UI User & Admin Dashboard (C#/HTML) |       |       | R [ ] |       |       |
|  - Integration Test dengan API         |       |       |       | R [ ] |       |
|  - README.md & Video Demo Recording    |       |       |       |       | R [ ] |
+----------------------------------------+-------+-------+-------+-------+-------+
Keterangan: R = Rencana (Planned), [x] = Selesai, [ ] = Belum Selesai
```

---

## 4. Keuntungan Kerja Paralel Tim 2 Orang

1. **Paralelisasi Beban Kerja (Efficiency):**
   * Developer 1 dapat fokus sepenuhnya pada logika krusial *transaction safety*, *concurrency*, dan *unit testing* tanpa terganggu oleh UI/UX.
   * Developer 2 dapat menyelesaikan tampilan Blazor WASM dan dokumentasi proyek secara independen.
2. **Efisiensi C# Shared DTOs:**
   * Penggunaan DTO bersama (`Shared Library`) mempercepat koordinasi antara Developer 1 dan Developer 2 karena kontrak API sudah didefinisikan secara tegas sejak awal di C#.
3. **Redudansi & Cross-Testing:**
   * Pada Hari ke-4, kedua developer saling menguji *endpoint* dan *UI flow* (Developer 2 menguji Backend API, Developer 1 menguji *edge case* di Blazor UI) untuk memastikan nol *bug* saat *demo*.
