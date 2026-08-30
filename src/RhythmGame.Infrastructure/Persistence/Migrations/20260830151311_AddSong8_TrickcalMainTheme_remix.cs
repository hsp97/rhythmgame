using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSong8_TrickcalMainTheme_remix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 8 },
                column: "note_count",
                value: 365);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 8 },
                column: "note_count",
                value: 774);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 8 },
                columns: new[] { "level", "note_count" },
                values: new object[] { 13, 1233 });

            migrationBuilder.InsertData(
                table: "song_charts",
                columns: new[] { "difficulty", "key_mode", "song_id", "chart_hash", "level", "note_count" },
                values: new object[,]
                {
                    { 1, 4, 8, "hash08_4e", 5, 365 },
                    { 2, 4, 8, "hash08_4n", 9, 774 },
                    { 3, 4, 8, "hash08_4h", 14, 1233 }
                });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 8,
                columns: new[] { "bpm", "duration_ms" },
                values: new object[] { 156m, 130000 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 8 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 8 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 8 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 8 },
                column: "note_count",
                value: 562);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 8 },
                column: "note_count",
                value: 952);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 8 },
                columns: new[] { "level", "note_count" },
                values: new object[] { 12, 1420 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 8,
                columns: new[] { "bpm", "duration_ms" },
                values: new object[] { 160m, 160000 });
        }
    }
}
