namespace NusaParkEnggang.Models;

public class Pengguna
{
    public string IdPengguna { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string NamaPengguna { get; set; } = null!;
    public string Role { get; set; } = null!;

    public ICollection<LaporanKerusakan> LaporanKerusakan { get; set; } = new List<LaporanKerusakan>();
    public ICollection<Inspeksi> Inspeksi { get; set; } = new List<Inspeksi>();
}
