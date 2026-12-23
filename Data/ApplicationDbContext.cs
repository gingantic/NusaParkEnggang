using Microsoft.EntityFrameworkCore;
using NusaParkEnggang.Models;

namespace NusaParkEnggang.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<PengunjungHarian> PengunjungHarian => Set<PengunjungHarian>();
    public DbSet<Wahana> Wahana => Set<Wahana>();
    public DbSet<Pengguna> Pengguna => Set<Pengguna>();
    public DbSet<LaporanKerusakan> LaporanKerusakan => Set<LaporanKerusakan>();
    public DbSet<Inspeksi> Inspeksi => Set<Inspeksi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PengunjungHarian>(entity =>
        {
            entity.ToTable("Pengunjung_Harian");
            entity.HasKey(e => e.Tanggal);

            entity.Property(e => e.Tanggal).HasColumnName("Tanggal").HasColumnType("date");
            entity.Property(e => e.Hari).HasColumnName("Hari").HasMaxLength(15).IsUnicode(false);
            entity.Property(e => e.JumlahPengunjung).HasColumnName("Jumlah_Pengunjung");
            entity.Property(e => e.WahanaSempatTutup).HasColumnName("Wahana_Sempat_Tutup");
            entity.Property(e => e.JumlahKeluhan).HasColumnName("Jumlah_Keluhan");
        });

        modelBuilder.Entity<Wahana>(entity =>
        {
            entity.ToTable("Wahana");
            entity.HasKey(e => e.IdWahana);

            entity.Property(e => e.IdWahana).HasColumnName("ID_Wahana").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.NamaWahana).HasColumnName("Nama_Wahana").HasMaxLength(100).IsUnicode(false);
            entity.Property(e => e.Kategori).HasColumnName("Kategori").HasMaxLength(30).IsUnicode(false);
            entity.Property(e => e.KapasitasPerPutaran).HasColumnName("Kapasitas_per_Putaran");
            entity.Property(e => e.TinggiMinimalCm).HasColumnName("Tinggi_Minimal_cm");
            entity.Property(e => e.TahunBeroperasi).HasColumnName("Tahun_Beroperasi");
        });

        modelBuilder.Entity<Pengguna>(entity =>
        {
            entity.ToTable("Pengguna");
            entity.HasKey(e => e.IdPengguna);

            entity.Property(e => e.IdPengguna).HasColumnName("ID_Pengguna").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.Username).HasColumnName("Username").HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.PasswordHash).HasColumnName("Password_Hash").HasMaxLength(255).IsUnicode(false);
            entity.Property(e => e.NamaPengguna).HasColumnName("Nama_Pengguna").HasMaxLength(100).IsUnicode(false);
            entity.Property(e => e.Role).HasColumnName("Role").HasMaxLength(30).IsUnicode(false);

            entity.HasIndex(e => e.Username).IsUnique();
        });

        modelBuilder.Entity<LaporanKerusakan>(entity =>
        {
            entity.ToTable("Laporan_Kerusakan");
            entity.HasKey(e => e.IdLaporan);

            entity.Property(e => e.IdLaporan).HasColumnName("ID_Laporan").HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.IdWahana).HasColumnName("ID_Wahana").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.IdInspeksi).HasColumnName("ID_Inspeksi").HasMaxLength(30).IsUnicode(false);
            entity.Property(e => e.IdPenggunaTeknisi).HasColumnName("ID_Pengguna_Teknisi").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.TanggalLapor).HasColumnName("Tanggal_Lapor").HasColumnType("date");
            entity.Property(e => e.JamLapor).HasColumnName("Jam_Lapor").HasColumnType("time");
            entity.Property(e => e.Sumber).HasColumnName("Sumber").HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.Kategori).HasColumnName("Kategori").HasMaxLength(30).IsUnicode(false);
            entity.Property(e => e.Tingkat).HasColumnName("Tingkat").HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.Status).HasColumnName("Status").HasMaxLength(30).IsUnicode(false);
            entity.Property(e => e.Prioritas).HasColumnName("Prioritas").HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.TanggalSelesai).HasColumnName("Tanggal_Selesai").HasColumnType("date");
            entity.Property(e => e.DurasiTutupJam).HasColumnName("Durasi_Tutup_Jam").HasPrecision(8, 2);

            entity.HasOne(e => e.Wahana)
                .WithMany(w => w.LaporanKerusakan)
                .HasForeignKey(e => e.IdWahana)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.PenggunaTeknisi)
                .WithMany(p => p.LaporanKerusakan)
                .HasForeignKey(e => e.IdPenggunaTeknisi)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Inspeksi)
                .WithOne(i => i.LaporanKerusakan)
                .HasForeignKey<LaporanKerusakan>(e => e.IdInspeksi)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.IdInspeksi)
                .IsUnique()
                .HasFilter("[ID_Inspeksi] IS NOT NULL");
        });

        modelBuilder.Entity<Inspeksi>(entity =>
        {
            entity.ToTable("Inspeksi");
            entity.HasKey(e => e.IdInspeksi);

            entity.Property(e => e.IdInspeksi).HasColumnName("ID_Inspeksi").HasMaxLength(30).IsUnicode(false);
            entity.Property(e => e.Tanggal).HasColumnName("Tanggal").HasColumnType("date");
            entity.Property(e => e.IdWahana).HasColumnName("ID_Wahana").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.IdPenggunaOperator).HasColumnName("ID_Pengguna_Operator").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.SabukPengaman).HasColumnName("Sabuk_Pengaman").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.SistemRem).HasColumnName("Sistem_Rem").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.Kebersihan).HasColumnName("Kebersihan").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.RambuPeringatan).HasColumnName("Rambu_Peringatan").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.UjiTanpaPenumpang).HasColumnName("Uji_Tanpa_Penumpang").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.Hasil).HasColumnName("Hasil").HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.JamSelesai).HasColumnName("Jam_Selesai").HasColumnType("time");
            entity.Property(e => e.Catatan).HasColumnName("Catatan").HasColumnType("text");

            entity.HasOne(e => e.Wahana)
                .WithMany(w => w.Inspeksi)
                .HasForeignKey(e => e.IdWahana)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.PenggunaOperator)
                .WithMany(p => p.Inspeksi)
                .HasForeignKey(e => e.IdPenggunaOperator)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
