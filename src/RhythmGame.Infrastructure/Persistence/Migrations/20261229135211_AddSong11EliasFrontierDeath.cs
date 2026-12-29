using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSong11EliasFrontierDeath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "duration_ms", "is_playable", "rarity", "title" },
                values: new object[] { 11, 150m, 140267, true, 3, "엘리아스 프론티어 - 죽음" });

            migrationBuilder.InsertData(
                table: "song_charts",
                columns: new[] { "difficulty", "key_mode", "song_id", "chart_hash", "level", "note_count" },
                values: new object[,]
                {
                    { 1, 4, 11, "bbf9abf9fd21a370aab966fc92dfc00022ca800a751f36d3037a57cdcbe843b1", 4, 368 },
                    { 2, 4, 11, "abab05bfd544d531abe21a4cad8331cbd5b4ac05bf00d95010a21b26169d8464", 7, 692 },
                    { 3, 4, 11, "b7fa033ff43e1d8f6614f68f0a0859ffc445b945603c4ad6f78756efa4ea6c71", 11, 972 },
                    { 1, 6, 11, "db77d7215e05ce9d735fb63c5a9c9e931c27923165b4afc6d285177979e9ec4f", 5, 380 },
                    { 2, 6, 11, "5e724a41ddc445286fb4512a4699e414aa43e0a6516800d41ddca3809173bdab", 8, 729 },
                    { 3, 6, 11, "d775b41ef9930e929788d1e9bee39135e4f43a1e5d56de4c44edc9ff97127714", 12, 1026 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 11 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 11 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 11 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 11 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 11 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 11 });

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 11);
        }
    }
}
