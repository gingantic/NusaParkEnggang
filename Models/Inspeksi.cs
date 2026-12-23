namespace NusaParkEnggang.Models;

public class Inspeksi
{
    public string IdInspeksi { get; set; } = null!;
    public DateOnly Tanggal { get; set; }
    public string IdWahana { get; set; } = null!;
    public string IdPenggunaOperator { get; set; } = null!;
    public string SabukPengaman { get; set; } = null!;
    public string SistemRem { get; set; } = null!;
    public string Kebersihan { get; set; } = null!;
    public string RambuPeringatan { get; set; } = null!;
    public string UjiTanpaPenumpang { get; set; } = null!;
    public string Hasil { get; set; } = null!;
    public TimeOnly JamSelesai { get; set; }
    public string? Catatan { get; set; }

    public Wahana Wahana { get; set; } = null!;
    public Pengguna PenggunaOperator { get; set; } = null!;
    public LaporanKerusakan? LaporanKerusakan { get; set; }
}
