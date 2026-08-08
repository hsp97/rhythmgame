using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSongCharts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_song_keymode_score",
                table: "scores");

            migrationBuilder.DropColumn(
                name: "chart_hash",
                table: "songs");

            migrationBuilder.DropColumn(
                name: "note_count",
                table: "songs");

            migrationBuilder.DropColumn(
                name: "note_count_4",
                table: "songs");

            migrationBuilder.AddColumn<int>(
                name: "difficulty",
                table: "scores",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<int>(
                name: "difficulty",
                table: "play_sessions",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<int>(
                name: "key_mode",
                table: "play_sessions",
                type: "integer",
                nullable: false,
                defaultValue: 6);

            migrationBuilder.CreateTable(
                name: "song_charts",
                columns: table => new
                {
                    song_id = table.Column<int>(type: "integer", nullable: false),
                    key_mode = table.Column<int>(type: "integer", nullable: false),
                    difficulty = table.Column<int>(type: "integer", nullable: false),
                    level = table.Column<int>(type: "integer", nullable: false),
                    note_count = table.Column<int>(type: "integer", nullable: false),
                    chart_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_song_charts", x => new { x.song_id, x.key_mode, x.difficulty });
                    table.ForeignKey(
                        name: "FK_song_charts_songs_song_id",
                        column: x => x.song_id,
                        principalTable: "songs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "song_charts",
                columns: new[] { "difficulty", "key_mode", "song_id", "chart_hash", "level", "note_count" },
                values: new object[,]
                {
                    { 2, 6, 1, "hash01", 6, 559 },
                    { 2, 6, 4, "hash04", 11, 1788 },
                    { 2, 4, 5, "hash05_4k", 4, 496 },
                    { 2, 6, 5, "hash05", 4, 496 },
                    { 2, 4, 6, "hash06_4k", 5, 549 },
                    { 2, 6, 6, "hash06", 5, 545 },
                    { 2, 4, 7, "hash07_4k", 7, 530 },
                    { 2, 6, 7, "hash07", 7, 558 }
                });

            migrationBuilder.CreateIndex(
                name: "idx_song_keymode_difficulty_score",
                table: "scores",
                columns: new[] { "song_id", "key_mode", "difficulty", "score_value" },
                descending: new[] { false, false, false, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "song_charts");

            migrationBuilder.DropIndex(
                name: "idx_song_keymode_difficulty_score",
                table: "scores");

            migrationBuilder.DropColumn(
                name: "difficulty",
                table: "scores");

            migrationBuilder.DropColumn(
                name: "difficulty",
                table: "play_sessions");

            migrationBuilder.DropColumn(
                name: "key_mode",
                table: "play_sessions");

            migrationBuilder.AddColumn<string>(
                name: "chart_hash",
                table: "songs",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "note_count",
                table: "songs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "note_count_4",
                table: "songs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "hash01", 559 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "hash04", 1788 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "chart_hash", "note_count", "note_count_4" },
                values: new object[] { "hash05", 496, 496 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "chart_hash", "note_count", "note_count_4" },
                values: new object[] { "hash06", 545, 549 });

            migrationBuilder.UpdateData(
                table: "songs",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "chart_hash", "note_count", "note_count_4" },
                values: new object[] { "hash07", 558, 530 });

            migrationBuilder.CreateIndex(
                name: "idx_song_keymode_score",
                table: "scores",
                columns: new[] { "song_id", "key_mode", "score_value" },
                descending: new[] { false, false, true });
        }
    }
}
