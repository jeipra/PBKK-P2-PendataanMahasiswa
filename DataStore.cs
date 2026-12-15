using System.Text.Json;

namespace SistemPendataanMahasiswa;

/// <summary>Menyimpan dan memuat data mahasiswa dari file JSON.</summary>
public class DataStore
{
    private readonly string _path;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public List<Mahasiswa> Data { get; private set; } = new();

    public DataStore(string path)
    {
        _path = path;
        Load();
    }

    private void Load()
    {
        if (!File.Exists(_path)) return;
        try
        {
            var json = File.ReadAllText(_path);
            Data = JsonSerializer.Deserialize<List<Mahasiswa>>(json) ?? new();
        }
        catch (JsonException)
        {
            Data = new();
        }
    }

    private void Save() => File.WriteAllText(_path, JsonSerializer.Serialize(Data, Options));

    public bool Tambah(Mahasiswa m)
    {
        if (Data.Any(x => x.Nim.Equals(m.Nim, StringComparison.OrdinalIgnoreCase)))
            return false;
        Data.Add(m);
        Save();
        return true;
    }

    public bool Hapus(string nim)
    {
        var item = Data.FirstOrDefault(x => x.Nim.Equals(nim, StringComparison.OrdinalIgnoreCase));
        if (item == null) return false;
        Data.Remove(item);
        Save();
        return true;
    }

    public List<Mahasiswa> Cari(string kata) =>
        Data.Where(x => x.Nim.Contains(kata, StringComparison.OrdinalIgnoreCase)
                     || x.Nama.Contains(kata, StringComparison.OrdinalIgnoreCase))
            .ToList();
}
