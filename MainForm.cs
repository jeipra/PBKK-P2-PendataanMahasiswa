namespace SistemPendataanMahasiswa;

public class MainForm : Form
{
    private readonly DataStore _store =
        new(Path.Combine(AppContext.BaseDirectory, "mahasiswa.json"));

    private readonly TextBox _txtNim = new() { Width = 160 };
    private readonly TextBox _txtNama = new() { Width = 260 };
    private readonly TextBox _txtCari = new() { Width = 260 };
    private readonly DataGridView _grid = new();

    public MainForm()
    {
        Text = "Sistem Pendataan Mahasiswa";
        Size = new Size(720, 520);
        MinimumSize = new Size(620, 420);
        StartPosition = FormStartPosition.CenterScreen;

        // --- Input tambah data ---
        var grpTambah = new GroupBox { Text = "Tambah Mahasiswa", Dock = DockStyle.Top, Height = 80 };
        var panelTambah = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8, 6, 8, 0) };
        var btnTambah = new Button { Text = "Tambah", AutoSize = true };
        btnTambah.Click += (_, _) => Tambah();
        panelTambah.Controls.AddRange(new Control[]
        {
            Label("NIM:"), _txtNim, Label("Nama:"), _txtNama, btnTambah
        });
        grpTambah.Controls.Add(panelTambah);

        // --- Pencarian ---
        var grpCari = new GroupBox { Text = "Cari (NIM atau Nama)", Dock = DockStyle.Top, Height = 70 };
        var panelCari = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8, 6, 8, 0) };
        var btnCari = new Button { Text = "Cari", AutoSize = true };
        var btnSemua = new Button { Text = "Tampilkan Semua", AutoSize = true };
        btnCari.Click += (_, _) => Cari();
        btnSemua.Click += (_, _) => TampilkanSemua();
        _txtCari.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { Cari(); e.SuppressKeyPress = true; }
        };
        panelCari.Controls.AddRange(new Control[] { _txtCari, btnCari, btnSemua });
        grpCari.Controls.Add(panelCari);

        // --- Tombol bawah ---
        var panelBawah = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 45,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(8)
        };
        var btnKeluar = new Button { Text = "Keluar", AutoSize = true };
        var btnHapus = new Button { Text = "Hapus", AutoSize = true };
        btnKeluar.Click += (_, _) => Close();
        btnHapus.Click += (_, _) => Hapus();
        panelBawah.Controls.AddRange(new Control[] { btnKeluar, btnHapus });

        // --- Tabel ---
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.MultiSelect = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.RowHeadersVisible = false;
        _grid.Columns.Add("Nim", "NIM");
        _grid.Columns.Add("Nama", "Nama");

        // Urutan penambahan: Fill dulu, lalu Top/Bottom agar tata letak benar.
        Controls.Add(_grid);
        Controls.Add(panelBawah);
        Controls.Add(grpCari);
        Controls.Add(grpTambah);

        TampilkanSemua();
    }

    private static Label Label(string teks) =>
        new() { Text = teks, AutoSize = true, Margin = new Padding(3, 7, 3, 0) };

    private void Isi(IEnumerable<Mahasiswa> daftar)
    {
        _grid.Rows.Clear();
        foreach (var m in daftar)
            _grid.Rows.Add(m.Nim, m.Nama);
    }

    private void TampilkanSemua()
    {
        _txtCari.Clear();
        Isi(_store.Data);
    }

    private void Tambah()
    {
        var nim = _txtNim.Text.Trim();
        var nama = _txtNama.Text.Trim();

        if (nim.Length == 0 || nama.Length == 0)
        {
            MessageBox.Show("NIM dan Nama wajib diisi.", "Peringatan",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!_store.Tambah(new Mahasiswa { Nim = nim, Nama = nama }))
        {
            MessageBox.Show($"NIM {nim} sudah terdaftar.", "Peringatan",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _txtNim.Clear();
        _txtNama.Clear();
        TampilkanSemua();
    }

    private void Cari()
    {
        var kata = _txtCari.Text.Trim();
        if (kata.Length == 0)
        {
            TampilkanSemua();
            return;
        }

        var hasil = _store.Cari(kata);
        Isi(hasil);
        if (hasil.Count == 0)
            MessageBox.Show("Data tidak ditemukan.", "Informasi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Hapus()
    {
        if (_grid.CurrentRow == null)
        {
            MessageBox.Show("Pilih data yang akan dihapus.", "Peringatan",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var nim = _grid.CurrentRow.Cells[0].Value?.ToString() ?? "";
        var nama = _grid.CurrentRow.Cells[1].Value?.ToString() ?? "";

        var konfirmasi = MessageBox.Show($"Hapus data {nim} - {nama}?", "Konfirmasi",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (konfirmasi != DialogResult.Yes) return;

        _store.Hapus(nim);
        TampilkanSemua();
    }
}
