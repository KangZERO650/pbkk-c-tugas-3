# StudentRegistrationApp — Tugas Pertemuan 4 PBKK C (2026)

Aplikasi desktop **Student Registration App** berbasis **WPF C# (`.NET 10`)** mengikuti modul resmi `HOL1.pdf` (Steps 1–11 + Tantangan Pengembangan Level 1 & Level 2) mata kuliah **Pemrograman Berbasis Kerangka Kerja (PBKK C)**.

- **Nama:** Aminudin Wijaya
- **NRP:** `5025241242`
- **Kelas:** PBKK C - 2026

---

## Struktur Proyek

```text
StudentRegistrationApp/
├── StudentRegistrationApp.csproj   # .NET 10 WPF (0 dependensi eksternal)
├── App.xaml / App.xaml.cs          # Konfigurasi aplikasi
├── AssemblyInfo.cs
├── MainWindow.xaml                 # Antarmuka 2 kolom (Form Registrasi & Data Mahasiswa)
└── MainWindow.xaml.cs              # Logika code-behind (validasi, CRUD, pencarian, counter)
```

---

## Fitur

- **Form Registrasi (7 field):** `NIM`, `Nama Mahasiswa`, `Program Studi` (`ComboBox`: Teknik Informatika, Sistem Informasi, Manajemen, Akuntansi), `Jenis Kelamin` (`RadioButton`), `Tanggal Lahir` (`DatePicker`), `Alamat` (multi-line), dan `Nomor Telepon`.
- **Validasi Input:** Pesan wajib `HOL1.pdf` Step 8 + validasi NIM angka `8–12` digit unik, tanggal lahir valid sebelum hari ini, alamat tidak kosong, dan nomor telepon `10–13` digit.
- **Operasi CRUD In-Memory (`ObservableCollection` + `DataGrid`):** `Simpan`, klik baris → `Update`, `Reset`, dan `Hapus` dengan dialog konfirmasi `Yes/No`.
- **Pencarian Real-Time & Counter:** Filter langsung pada `NIM`, `Nama`, atau `Program Studi` disertai pembaruan counter jumlah mahasiswa otomatis.

---

## Cara Menjalankan

```powershell
cd StudentRegistrationApp
dotnet build --configuration Release
dotnet run
```
