using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedSongs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "chart_hash", "duration_ms", "is_free", "is_playable", "note_count", "rarity", "title" },
                values: new object[,]
                {
                    { 1, 120m, "hash01", 180000, true, true, 320, 1, "Beginner's Melody" },
                    { 2, 110m, "hash02", 175000, true, true, 300, 1, "First Step" }
                });

            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "chart_hash", "duration_ms", "is_playable", "note_count", "rarity", "title" },
                values: new object[,]
                {
                    { 3, 140m, "hash03", 190000, true, 410, 1, "Pixel Dance" },
                    { 4, 150m, "hash04", 200000, true, 450, 1, "Neon Run" },
                    { 5, 128m, "hash05", 185000, true, 360, 1, "Cloud Hopper" }
                });

            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "chart_hash", "duration_ms", "note_count", "rarity", "title" },
                values: new object[,]
                {
                    { 6, 132m, "hash06", 188000, 370, 1, "Sunset Drive" },
                    { 7, 100m, "hash07", 170000, 280, 1, "Morning Dew" },
                    { 8, 95m, "hash08", 165000, 260, 1, "Lazy River" },
                    { 9, 105m, "hash09", 172000, 290, 1, "Quiet Town" },
                    { 10, 160m, "hash10", 195000, 470, 2, "Electric Pulse" },
                    { 11, 155m, "hash11", 192000, 440, 2, "Crimson Sky" },
                    { 12, 148m, "hash12", 187000, 420, 2, "Frozen Heart" },
                    { 13, 170m, "hash13", 205000, 510, 2, "Thunder Strike" },
                    { 14, 165m, "hash14", 198000, 480, 2, "Galaxy Express" },
                    { 15, 180m, "hash15", 210000, 560, 3, "Eternal Legend" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 15);
        }
    }
}
