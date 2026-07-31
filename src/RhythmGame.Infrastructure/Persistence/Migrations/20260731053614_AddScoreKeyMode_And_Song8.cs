using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddScoreKeyMode_And_Song8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_song_score",
                table: "scores");

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.AddColumn<int>(
                name: "key_mode",
                table: "scores",
                type: "integer",
                nullable: false,
                defaultValue: 6);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 1,
                column: "duration_ms",
                value: 128000);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 4,
                column: "duration_ms",
                value: 183000);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 5,
                column: "duration_ms",
                value: 108000);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "duration_ms", "rarity" },
                values: new object[] { 208000, 1 });

            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "chart_hash", "duration_ms", "is_playable", "note_count", "note_count_4", "rarity", "title" },
                values: new object[] { 7, 128m, "hash07", 75000, true, 558, 530, 2, "본 교관은 교주에게 실망했다. (트릭컬 리바이브 ost)" });

            migrationBuilder.CreateIndex(
                name: "idx_song_keymode_score",
                table: "scores",
                columns: new[] { "song_id", "key_mode", "score_value" },
                descending: new[] { false, false, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_song_keymode_score",
                table: "scores");

            migrationBuilder.DropColumn(
                name: "key_mode",
                table: "scores");

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 1,
                column: "duration_ms",
                value: 180000);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 4,
                column: "duration_ms",
                value: 200000);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 5,
                column: "duration_ms",
                value: 180000);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "duration_ms", "rarity" },
                values: new object[] { 240000, 2 });

            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "chart_hash", "duration_ms", "is_free", "is_playable", "note_count", "rarity", "title" },
                values: new object[] { 2, 110m, "hash02", 175000, true, true, 1034, 1, "MAESTRO THEME (TFT OST)" });

            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "chart_hash", "duration_ms", "is_playable", "note_count", "rarity", "title" },
                values: new object[] { 3, 140m, "hash03", 190000, true, 1197, 3, "Siver Scrapes (LoL OST)" });

            migrationBuilder.CreateIndex(
                name: "idx_song_score",
                table: "scores",
                columns: new[] { "song_id", "score_value" },
                descending: new[] { false, true });
        }
    }
}
