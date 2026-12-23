using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NusaParkEnggang.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pengguna",
                columns: table => new
                {
                    ID_Pengguna = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Username = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Password_Hash = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    Nama_Pengguna = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pengguna", x => x.ID_Pengguna);
                });

            migrationBuilder.CreateTable(
                name: "Pengunjung_Harian",
                columns: table => new
                {
                    Tanggal = table.Column<DateOnly>(type: "date", nullable: false),
                    Hari = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    Jumlah_Pengunjung = table.Column<int>(type: "int", nullable: false),
                    Wahana_Sempat_Tutup = table.Column<int>(type: "int", nullable: false),
                    Jumlah_Keluhan = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pengunjung_Harian", x => x.Tanggal);
                });

            migrationBuilder.CreateTable(
                name: "Wahana",
                columns: table => new
                {
                    ID_Wahana = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Nama_Wahana = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Kategori = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    Kapasitas_per_Putaran = table.Column<int>(type: "int", nullable: false),
                    Tinggi_Minimal_cm = table.Column<int>(type: "int", nullable: false),
                    Tahun_Beroperasi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wahana", x => x.ID_Wahana);
                });

            migrationBuilder.CreateTable(
                name: "Inspeksi",
                columns: table => new
                {
                    ID_Inspeksi = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    Tanggal = table.Column<DateOnly>(type: "date", nullable: false),
                    ID_Wahana = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    ID_Pengguna_Operator = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Sabuk_Pengaman = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Sistem_Rem = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Kebersihan = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Rambu_Peringatan = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Uji_Tanpa_Penumpang = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Hasil = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Jam_Selesai = table.Column<TimeOnly>(type: "time", nullable: false),
                    Catatan = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inspeksi", x => x.ID_Inspeksi);
                    table.ForeignKey(
                        name: "FK_Inspeksi_Pengguna_ID_Pengguna_Operator",
                        column: x => x.ID_Pengguna_Operator,
                        principalTable: "Pengguna",
                        principalColumn: "ID_Pengguna",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inspeksi_Wahana_ID_Wahana",
                        column: x => x.ID_Wahana,
                        principalTable: "Wahana",
                        principalColumn: "ID_Wahana",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Laporan_Kerusakan",
                columns: table => new
                {
                    ID_Laporan = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    ID_Wahana = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    ID_Inspeksi = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    ID_Pengguna_Teknisi = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    Tanggal_Lapor = table.Column<DateOnly>(type: "date", nullable: false),
                    Jam_Lapor = table.Column<TimeOnly>(type: "time", nullable: false),
                    Sumber = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Kategori = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    Tingkat = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    Prioritas = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Tanggal_Selesai = table.Column<DateOnly>(type: "date", nullable: true),
                    Durasi_Tutup_Jam = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Laporan_Kerusakan", x => x.ID_Laporan);
                    table.ForeignKey(
                        name: "FK_Laporan_Kerusakan_Inspeksi_ID_Inspeksi",
                        column: x => x.ID_Inspeksi,
                        principalTable: "Inspeksi",
                        principalColumn: "ID_Inspeksi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Laporan_Kerusakan_Pengguna_ID_Pengguna_Teknisi",
                        column: x => x.ID_Pengguna_Teknisi,
                        principalTable: "Pengguna",
                        principalColumn: "ID_Pengguna",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Laporan_Kerusakan_Wahana_ID_Wahana",
                        column: x => x.ID_Wahana,
                        principalTable: "Wahana",
                        principalColumn: "ID_Wahana",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inspeksi_ID_Pengguna_Operator",
                table: "Inspeksi",
                column: "ID_Pengguna_Operator");

            migrationBuilder.CreateIndex(
                name: "IX_Inspeksi_ID_Wahana",
                table: "Inspeksi",
                column: "ID_Wahana");

            migrationBuilder.CreateIndex(
                name: "IX_Laporan_Kerusakan_ID_Inspeksi",
                table: "Laporan_Kerusakan",
                column: "ID_Inspeksi",
                unique: true,
                filter: "[ID_Inspeksi] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Laporan_Kerusakan_ID_Pengguna_Teknisi",
                table: "Laporan_Kerusakan",
                column: "ID_Pengguna_Teknisi");

            migrationBuilder.CreateIndex(
                name: "IX_Laporan_Kerusakan_ID_Wahana",
                table: "Laporan_Kerusakan",
                column: "ID_Wahana");

            migrationBuilder.CreateIndex(
                name: "IX_Pengguna_Username",
                table: "Pengguna",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Laporan_Kerusakan");

            migrationBuilder.DropTable(
                name: "Pengunjung_Harian");

            migrationBuilder.DropTable(
                name: "Inspeksi");

            migrationBuilder.DropTable(
                name: "Pengguna");

            migrationBuilder.DropTable(
                name: "Wahana");
        }
    }
}
