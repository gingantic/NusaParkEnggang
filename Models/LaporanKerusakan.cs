namespace NusaParkEnggang.Models;

public class LaporanKerusakan
{
    public string IdLaporan { get; set; } = null!;
    public string IdWahana { get; set; } = null!;
    public string? IdInspeksi { get; set; }
    public string? IdPenggunaTeknisi { get; set; }
    public DateOnly TanggalLapor { get; set; }
    public TimeOnly JamLapor { get; set; }
    public string Sumber { get; set; } = null!;
    public string Kategori { get; set; } = null!;
    public string Tingkat { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string Prioritas { get; set; } = null!;
    public DateOnly? TanggalSelesai { get; set; }
    public decimal? DurasiTutupJam { get; set; }

    public Wahana Wahana { get; set; } = null!;
    public Inspeksi? Inspeksi { get; set; }
    public Pengguna? PenggunaTeknisi { get; set; }
}
