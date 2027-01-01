using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Restoran",
                columns: table => new
                {
                    IdRestoran = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Adresa = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Restoran", x => x.IdRestoran);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Smena",
                columns: table => new
                {
                    IdSmena = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Datum = table.Column<DateOnly>(type: "date", nullable: false),
                    Pocetak = table.Column<TimeOnly>(type: "time", nullable: false),
                    Kraj = table.Column<TimeOnly>(type: "time", nullable: false),
                    IdRestoran = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Smena", x => x.IdSmena);
                    table.UniqueConstraint("AK_Smena_IdSmena_IdRestoran", x => new { x.IdSmena, x.IdRestoran });
                    table.CheckConstraint("CK_Smena_Vreme", "[Kraj] > [Pocetak]");
                    table.ForeignKey(
                        name: "FK_Smena_Restoran_IdRestoran",
                        column: x => x.IdRestoran,
                        principalTable: "Restoran",
                        principalColumn: "IdRestoran",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Stanica",
                columns: table => new
                {
                    IdRestoran = table.Column<int>(type: "int", nullable: false),
                    IdStanica = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stanica", x => new { x.IdRestoran, x.IdStanica });
                    table.ForeignKey(
                        name: "FK_Stanica_Restoran_IdRestoran",
                        column: x => x.IdRestoran,
                        principalTable: "Restoran",
                        principalColumn: "IdRestoran",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Zaposleni",
                columns: table => new
                {
                    IdZaposleni = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prezime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DatumRodjenja = table.Column<DateOnly>(type: "date", nullable: false),
                    Vrsta = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdRestoran = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zaposleni", x => x.IdZaposleni);
                    table.ForeignKey(
                        name: "FK_Zaposleni_Restoran_IdRestoran",
                        column: x => x.IdRestoran,
                        principalTable: "Restoran",
                        principalColumn: "IdRestoran",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Potreba",
                columns: table => new
                {
                    IdPotreba = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PotrebanBroj = table.Column<int>(type: "int", nullable: false),
                    Pocetak = table.Column<TimeOnly>(type: "time", nullable: false),
                    Kraj = table.Column<TimeOnly>(type: "time", nullable: false),
                    DanUNedelji = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    IdRestoran = table.Column<int>(type: "int", nullable: false),
                    IdStanica = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Potreba", x => x.IdPotreba);
                    table.CheckConstraint("CK_Potreba_Broj", "[PotrebanBroj] > 0");
                    table.CheckConstraint("CK_Potreba_Vreme", "[Kraj] > [Pocetak]");
                    table.ForeignKey(
                        name: "FK_Potreba_Stanica_IdRestoran_IdStanica",
                        columns: x => new { x.IdRestoran, x.IdStanica },
                        principalTable: "Stanica",
                        principalColumns: new[] { "IdRestoran", "IdStanica" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Dodela",
                columns: table => new
                {
                    IdSmena = table.Column<int>(type: "int", nullable: false),
                    IdZaposleni = table.Column<int>(type: "int", nullable: false),
                    IdRestoran = table.Column<int>(type: "int", nullable: false),
                    IdStanica = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dodela", x => new { x.IdSmena, x.IdZaposleni });
                    table.ForeignKey(
                        name: "FK_Dodela_Smena_IdSmena_IdRestoran",
                        columns: x => new { x.IdSmena, x.IdRestoran },
                        principalTable: "Smena",
                        principalColumns: new[] { "IdSmena", "IdRestoran" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Dodela_Stanica_IdRestoran_IdStanica",
                        columns: x => new { x.IdRestoran, x.IdStanica },
                        principalTable: "Stanica",
                        principalColumns: new[] { "IdRestoran", "IdStanica" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Dodela_Zaposleni_IdZaposleni",
                        column: x => x.IdZaposleni,
                        principalTable: "Zaposleni",
                        principalColumn: "IdZaposleni",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MenadzerSmene",
                columns: table => new
                {
                    IdZaposleni = table.Column<int>(type: "int", nullable: false),
                    MenadzerOd = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenadzerSmene", x => x.IdZaposleni);
                    table.ForeignKey(
                        name: "FK_MenadzerSmene_Zaposleni_IdZaposleni",
                        column: x => x.IdZaposleni,
                        principalTable: "Zaposleni",
                        principalColumn: "IdZaposleni",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Nalog",
                columns: table => new
                {
                    IdNalog = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdZaposleni = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nalog", x => x.IdNalog);
                    table.ForeignKey(
                        name: "FK_Nalog_Zaposleni_IdZaposleni",
                        column: x => x.IdZaposleni,
                        principalTable: "Zaposleni",
                        principalColumn: "IdZaposleni",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Obuka",
                columns: table => new
                {
                    IdZaposleni = table.Column<int>(type: "int", nullable: false),
                    IdRestoran = table.Column<int>(type: "int", nullable: false),
                    IdStanica = table.Column<int>(type: "int", nullable: false),
                    DatumObuke = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Obuka", x => new { x.IdZaposleni, x.IdRestoran, x.IdStanica });
                    table.ForeignKey(
                        name: "FK_Obuka_Stanica_IdRestoran_IdStanica",
                        columns: x => new { x.IdRestoran, x.IdStanica },
                        principalTable: "Stanica",
                        principalColumns: new[] { "IdRestoran", "IdStanica" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Obuka_Zaposleni_IdZaposleni",
                        column: x => x.IdZaposleni,
                        principalTable: "Zaposleni",
                        principalColumn: "IdZaposleni",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Radnik",
                columns: table => new
                {
                    IdZaposleni = table.Column<int>(type: "int", nullable: false),
                    Zvanje = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Radnik", x => x.IdZaposleni);
                    table.ForeignKey(
                        name: "FK_Radnik_Zaposleni_IdZaposleni",
                        column: x => x.IdZaposleni,
                        principalTable: "Zaposleni",
                        principalColumn: "IdZaposleni",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_Nalog_UserId",
                        column: x => x.UserId,
                        principalTable: "Nalog",
                        principalColumn: "IdNalog",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_Nalog_UserId",
                        column: x => x.UserId,
                        principalTable: "Nalog",
                        principalColumn: "IdNalog",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_Nalog_UserId",
                        column: x => x.UserId,
                        principalTable: "Nalog",
                        principalColumn: "IdNalog",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_Nalog_UserId",
                        column: x => x.UserId,
                        principalTable: "Nalog",
                        principalColumn: "IdNalog",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Dodela_IdRestoran_IdStanica",
                table: "Dodela",
                columns: new[] { "IdRestoran", "IdStanica" });

            migrationBuilder.CreateIndex(
                name: "IX_Dodela_IdSmena_IdRestoran",
                table: "Dodela",
                columns: new[] { "IdSmena", "IdRestoran" });

            migrationBuilder.CreateIndex(
                name: "IX_Dodela_IdZaposleni",
                table: "Dodela",
                column: "IdZaposleni");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "Nalog",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_Nalog_IdZaposleni",
                table: "Nalog",
                column: "IdZaposleni",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Nalog",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Obuka_IdRestoran_IdStanica",
                table: "Obuka",
                columns: new[] { "IdRestoran", "IdStanica" });

            migrationBuilder.CreateIndex(
                name: "IX_Potreba_IdRestoran_IdStanica",
                table: "Potreba",
                columns: new[] { "IdRestoran", "IdStanica" });

            migrationBuilder.CreateIndex(
                name: "IX_Smena_IdRestoran",
                table: "Smena",
                column: "IdRestoran");

            migrationBuilder.CreateIndex(
                name: "IX_Zaposleni_IdRestoran",
                table: "Zaposleni",
                column: "IdRestoran");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Dodela");

            migrationBuilder.DropTable(
                name: "MenadzerSmene");

            migrationBuilder.DropTable(
                name: "Obuka");

            migrationBuilder.DropTable(
                name: "Potreba");

            migrationBuilder.DropTable(
                name: "Radnik");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Nalog");

            migrationBuilder.DropTable(
                name: "Smena");

            migrationBuilder.DropTable(
                name: "Stanica");

            migrationBuilder.DropTable(
                name: "Zaposleni");

            migrationBuilder.DropTable(
                name: "Restoran");
        }
    }
}
