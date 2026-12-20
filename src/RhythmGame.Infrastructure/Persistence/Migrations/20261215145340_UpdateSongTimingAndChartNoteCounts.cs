using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSongTimingAndChartNoteCounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 8 },
                column: "note_count",
                value: 375);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 8 },
                column: "note_count",
                value: 693);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 8 },
                column: "note_count",
                value: 1037);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 8 },
                column: "note_count",
                value: 402);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 8 },
                column: "note_count",
                value: 781);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 8 },
                column: "note_count",
                value: 1300);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "bpm", "duration_ms" },
                values: new object[] { 88m, 170040 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "bpm", "duration_ms" },
                values: new object[] { 160m, 180088 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "bpm", "duration_ms" },
                values: new object[] { 85m, 103680 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 6,
                column: "duration_ms",
                value: 205855);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "bpm", "duration_ms" },
                values: new object[] { 180m, 70170 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 8,
                column: "duration_ms",
                value: 124136);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 8 },
                column: "note_count",
                value: 365);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 8 },
                column: "note_count",
                value: 774);

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 8 },
                column: "note_count",
                value: 1233);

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
                column: "note_count",
                value: 1233);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "bpm", "duration_ms" },
                values: new object[] { 120m, 128000 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "bpm", "duration_ms" },
                values: new object[] { 158m, 183000 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "bpm", "duration_ms" },
                values: new object[] { 88m, 108000 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 6,
                column: "duration_ms",
                value: 208000);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "bpm", "duration_ms" },
                values: new object[] { 128m, 75000 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 8,
                column: "duration_ms",
                value: 130000);
        }
    }
}
