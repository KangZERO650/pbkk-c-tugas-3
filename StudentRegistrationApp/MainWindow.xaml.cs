using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace StudentRegistrationApp;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<Mahasiswa> _daftarMahasiswa = new();
    private readonly ICollectionView _mahasiswaView;
    private Mahasiswa? _sedangDiedit;

    public MainWindow()
    {
        InitializeComponent();

        _mahasiswaView = CollectionViewSource.GetDefaultView(_daftarMahasiswa);
        _mahasiswaView.Filter = FilterMahasiswa;
        dgMahasiswa.ItemsSource = _mahasiswaView;

        UpdateJumlah();
        txtNim.Focus();
    }

    private void BtnSimpan_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidasiInput(null, out string nim, out string nama, out string prodi, out string jenisKelamin, out DateTime tanggalLahir, out string alamat, out string telepon))
        {
            return;
        }

        _daftarMahasiswa.Add(new Mahasiswa
        {
            Nim = nim,
            Nama = nama,
            Prodi = prodi,
            JenisKelamin = jenisKelamin,
            TanggalLahir = tanggalLahir,
            Alamat = alamat,
            NoTelepon = telepon
        });

        _mahasiswaView.Refresh();
        UpdateJumlah();

        MessageBox.Show("Data mahasiswa berhasil disimpan!", "Informasi", MessageBoxButton.OK, MessageBoxImage.Information);
        ResetForm();
    }

    private void BtnUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (_sedangDiedit is null)
        {
            MessageBox.Show("Pilih data mahasiswa yang ingin diperbarui!", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!ValidasiInput(_sedangDiedit, out string nim, out string nama, out string prodi, out string jenisKelamin, out DateTime tanggalLahir, out string alamat, out string telepon))
        {
            return;
        }

        _sedangDiedit.Nim = nim;
        _sedangDiedit.Nama = nama;
        _sedangDiedit.Prodi = prodi;
        _sedangDiedit.JenisKelamin = jenisKelamin;
        _sedangDiedit.TanggalLahir = tanggalLahir;
        _sedangDiedit.Alamat = alamat;
        _sedangDiedit.NoTelepon = telepon;

        _mahasiswaView.Refresh();
        UpdateJumlah();

        MessageBox.Show("Data mahasiswa berhasil diperbarui!", "Informasi", MessageBoxButton.OK, MessageBoxImage.Information);
        ResetForm();
    }

    private void BtnHapus_Click(object sender, RoutedEventArgs e)
    {
        if (dgMahasiswa.SelectedItem is not Mahasiswa terpilih)
        {
            MessageBox.Show("Pilih data yang ingin dihapus!", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var konfirmasi = MessageBox.Show(
            $"Apakah Anda yakin ingin menghapus data {terpilih.Nama} ({terpilih.Nim})?",
            "Konfirmasi Hapus",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (konfirmasi != MessageBoxResult.Yes)
        {
            return;
        }

        _daftarMahasiswa.Remove(terpilih);
        _mahasiswaView.Refresh();
        UpdateJumlah();
        ResetForm();
    }

    private void BtnReset_Click(object sender, RoutedEventArgs e)
    {
        ResetForm();
    }

    private void DgMahasiswa_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgMahasiswa.SelectedItem is not Mahasiswa mhs)
        {
            return;
        }

        _sedangDiedit = mhs;
        txtNim.Text = mhs.Nim;
        txtNama.Text = mhs.Nama;
        cmbProdi.SelectedValue = mhs.Prodi;
        rbLaki.IsChecked = mhs.JenisKelamin == "Laki-laki";
        rbPerempuan.IsChecked = mhs.JenisKelamin == "Perempuan";
        dpTanggalLahir.SelectedDate = mhs.TanggalLahir;
        txtAlamat.Text = mhs.Alamat;
        txtTelepon.Text = mhs.NoTelepon;

        btnSimpan.IsEnabled = false;
        btnUpdate.IsEnabled = true;
    }

    private void TxtCari_TextChanged(object sender, TextChangedEventArgs e)
    {
        _mahasiswaView.Refresh();
        UpdateJumlah();
    }

    private bool FilterMahasiswa(object item)
    {
        if (item is not Mahasiswa mhs)
        {
            return false;
        }

        string keyword = txtCari.Text.Trim();
        if (string.IsNullOrEmpty(keyword))
        {
            return true;
        }

        return mhs.Nim.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || mhs.Nama.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || mhs.Prodi.Contains(keyword, StringComparison.OrdinalIgnoreCase);
    }

    private bool ValidasiInput(
        Mahasiswa? sedangDiedit,
        out string nim,
        out string nama,
        out string prodi,
        out string jenisKelamin,
        out DateTime tanggalLahir,
        out string alamat,
        out string telepon)
    {
        nim = txtNim.Text.Trim();
        nama = txtNama.Text.Trim();
        prodi = cmbProdi.SelectedValue?.ToString() ?? string.Empty;
        jenisKelamin = rbLaki.IsChecked == true ? "Laki-laki" : rbPerempuan.IsChecked == true ? "Perempuan" : string.Empty;
        tanggalLahir = dpTanggalLahir.SelectedDate ?? default;
        alamat = txtAlamat.Text.Trim();
        telepon = txtTelepon.Text.Trim();

        // 4 validasi wajib HOL1.pdf Step 8 (pesan eksak)
        if (string.IsNullOrWhiteSpace(nim))
        {
            MessageBox.Show("NIM harus diisi!", "Validasi", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtNim.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(nama))
        {
            MessageBox.Show("Nama harus diisi!", "Validasi", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtNama.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(prodi))
        {
            MessageBox.Show("Pilih program studi!", "Validasi", MessageBoxButton.OK, MessageBoxImage.Warning);
            cmbProdi.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(jenisKelamin))
        {
            MessageBox.Show("Pilih jenis kelamin!", "Validasi", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Validasi tambahan Level 1-2
        if (nim.Length < 8 || nim.Length > 12 || !nim.All(char.IsDigit))
        {
            MessageBox.Show("NIM harus berupa 8 sampai 12 digit angka!", "Validasi", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtNim.Focus();
            return false;
        }

        string nimCek = nim;
        bool nimDuplikat = _daftarMahasiswa.Any(m =>
            !ReferenceEquals(m, sedangDiedit) &&
            m.Nim.Equals(nimCek, StringComparison.OrdinalIgnoreCase));

        if (nimDuplikat)
        {
            MessageBox.Show($"NIM {nim} sudah terdaftar!", "Validasi", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtNim.Focus();
            return false;
        }

        if (dpTanggalLahir.SelectedDate is null || tanggalLahir.Date >= DateTime.Today)
        {
            MessageBox.Show("Pilih tanggal lahir yang valid (sebelum hari ini)!", "Validasi", MessageBoxButton.OK, MessageBoxImage.Warning);
            dpTanggalLahir.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(alamat))
        {
            MessageBox.Show("Alamat harus diisi!", "Validasi", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtAlamat.Focus();
            return false;
        }

        if (telepon.Length < 10 || telepon.Length > 13 || !telepon.All(char.IsDigit))
        {
            MessageBox.Show("Nomor telepon harus berupa 10 sampai 13 digit angka!", "Validasi", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtTelepon.Focus();
            return false;
        }

        return true;
    }

    private void ResetForm()
    {
        _sedangDiedit = null;
        dgMahasiswa.SelectedItem = null;

        txtNim.Clear();
        txtNama.Clear();
        cmbProdi.SelectedIndex = -1;
        rbLaki.IsChecked = false;
        rbPerempuan.IsChecked = false;
        dpTanggalLahir.SelectedDate = null;
        txtAlamat.Clear();
        txtTelepon.Clear();

        btnSimpan.IsEnabled = true;
        btnUpdate.IsEnabled = false;
        txtNim.Focus();
    }

    private void UpdateJumlah()
    {
        int total = _daftarMahasiswa.Count;
        int tampil = _mahasiswaView.Cast<object>().Count();

        txtJumlah.Text = string.IsNullOrWhiteSpace(txtCari.Text)
            ? $"Jumlah Mahasiswa: {total}"
            : $"Menampilkan {tampil} dari {total} mahasiswa";
    }
}

public sealed class Mahasiswa
{
    public string Nim { get; set; } = string.Empty;
    public string Nama { get; set; } = string.Empty;
    public string Prodi { get; set; } = string.Empty;
    public string JenisKelamin { get; set; } = string.Empty;
    public DateTime TanggalLahir { get; set; }
    public string Alamat { get; set; } = string.Empty;
    public string NoTelepon { get; set; } = string.Empty;
}
