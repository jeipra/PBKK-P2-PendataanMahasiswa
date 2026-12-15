# Sistem Pendataan Mahasiswa

Aplikasi desktop sederhana untuk mendata mahasiswa, dibuat dengan C# (Windows Forms, .NET 8).

## Fitur

- Menambah data mahasiswa (NIM dan Nama)
- Mencari data berdasarkan NIM atau nama
- Menghapus data mahasiswa
- Menampilkan daftar semua mahasiswa
- Keluar dari aplikasi

Data disimpan di file `mahasiswa.json` pada folder aplikasi, sehingga tetap ada setelah aplikasi ditutup.

## Persyaratan

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Menjalankan

```bash
git clone <url-repository-anda>
cd SistemPendataanMahasiswa
dotnet run
```

Atau buka `SistemPendataanMahasiswa.csproj` di Visual Studio 2022 lalu tekan F5.

## Struktur

| File | Fungsi |
|------|--------|
| `Program.cs` | Titik masuk aplikasi |
| `MainForm.cs` | Tampilan dan aksi tombol |
| `DataStore.cs` | Penyimpanan data ke JSON |
| `Mahasiswa.cs` | Model data |
