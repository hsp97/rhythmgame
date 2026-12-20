using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSong9MaeumDaheunBom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "duration_ms", "is_playable", "rarity", "title" },
                values: new object[] { 9, 76m, 232153, true, 2, "마음 닿은 봄 (Full ver.)" });

            migrationBuilder.InsertData(
                table: "song_charts",
                columns: new[] { "difficulty", "key_mode", "song_id", "chart_hash", "level", "note_count" },
                values: new object[,]
                {
                    { 1, 4, 9, "dd05874795f739558e219fd0f4f66816e9be3680c34106b2cbf094d94568deb4", 3, 341 },
                    { 2, 4, 9, "041004870f4390f28652438b9dd8f913a65dc92e1e659324c8127f97c9d19ddd", 5, 582 },
                    { 3, 4, 9, "db667f9237677e145b51fe931b2f4059e855e29822e7c9b9fac398a9d93a5cb5", 8, 862 },
                    { 1, 6, 9, "7fd247eb1666297aac444e551759af13e93279c53f2db23aacc2e4f005c73133", 3, 363 },
                    { 2, 6, 9, "45ac2944933bef10ae566a134b2a5a1e926dec6e998148ad2d0822e74ec21e24", 6, 676 },
                    { 3, 6, 9, "83accd674b18cde8d2d1cb0a2f6d16a9814762b1d779b0393e74e52045c82d48", 9, 928 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 9 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 9 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 9 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 9 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 9 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 9 });

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 9);
        }
    }
}
