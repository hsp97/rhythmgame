using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSongCharts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 1,
                column: "note_count",
                value: 559);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 2,
                column: "note_count",
                value: 1034);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "note_count", "rarity", "title" },
                values: new object[] { 1197, 3, "Siver Scrapes (LoL OST)" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 1,
                column: "note_count",
                value: 557);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 2,
                column: "note_count",
                value: 1003);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "note_count", "rarity", "title" },
                values: new object[] { 410, 1, "Pixel Dance" });
        }
    }
}
