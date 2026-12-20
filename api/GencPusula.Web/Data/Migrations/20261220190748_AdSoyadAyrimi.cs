using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GencPusula.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdSoyadAyrimi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Ad",
                table: "KullaniciProfilleri",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Soyad",
                table: "KullaniciProfilleri",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE "KullaniciProfilleri"
                SET "Ad" = split_part(trim("AdSoyad"), ' ', 1),
                    "Soyad" = CASE
                        WHEN position(' ' in trim("AdSoyad")) > 0
                            THEN substring(trim("AdSoyad") from position(' ' in trim("AdSoyad")) + 1)
                        ELSE ''
                    END;
                """);

            migrationBuilder.DropColumn(
                name: "AdSoyad",
                table: "KullaniciProfilleri");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdSoyad",
                table: "KullaniciProfilleri",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE "KullaniciProfilleri"
                SET "AdSoyad" = trim(concat_ws(' ', "Ad", "Soyad"));
                """);

            migrationBuilder.DropColumn(
                name: "Ad",
                table: "KullaniciProfilleri");

            migrationBuilder.DropColumn(
                name: "Soyad",
                table: "KullaniciProfilleri");
        }
    }
}
