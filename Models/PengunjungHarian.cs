namespace NusaParkEnggang.Models;

public class PengunjungHarian
{
    public DateOnly Tanggal { get; set; }
    public string? Hari { get; set; }
    public int JumlahPengunjung { get; set; }
    public int WahanaSempatTutup { get; set; }
    public int JumlahKeluhan { get; set; }
}
