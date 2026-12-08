using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GencPusula.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class Hafta7KullaniciKontrolMaddeleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KullaniciKontrolMaddeleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KullaniciId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    KontrolListesiMaddesiId = table.Column<int>(type: "integer", nullable: false),
                    TamamlandiMi = table.Column<bool>(type: "boolean", nullable: false),
                    TamamlanmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KullaniciKontrolMaddeleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KullaniciKontrolMaddeleri_KontrolListesiMaddeleri_KontrolLi~",
                        column: x => x.KontrolListesiMaddesiId,
                        principalTable: "KontrolListesiMaddeleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciKontrolMaddeleri_KontrolListesiMaddesiId",
                table: "KullaniciKontrolMaddeleri",
                column: "KontrolListesiMaddesiId");

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciKontrolMaddeleri_KullaniciId_KontrolListesiMaddesi~",
                table: "KullaniciKontrolMaddeleri",
                columns: new[] { "KullaniciId", "KontrolListesiMaddesiId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KullaniciKontrolMaddeleri");
        }
    }
}
