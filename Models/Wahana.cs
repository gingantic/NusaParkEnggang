namespace NusaParkEnggang.Models;

public class Wahana
{
    public string IdWahana { get; set; } = null!;
    public string NamaWahana { get; set; } = null!;
    public string Kategori { get; set; } = null!;
    public int KapasitasPerPutaran { get; set; }
    public int TinggiMinimalCm { get; set; }
    public int TahunBeroperasi { get; set; }

    public ICollection<LaporanKerusakan> LaporanKerusakan { get; set; } = new List<LaporanKerusakan>();
    public ICollection<Inspeksi> Inspeksi { get; set; } = new List<Inspeksi>();
}
