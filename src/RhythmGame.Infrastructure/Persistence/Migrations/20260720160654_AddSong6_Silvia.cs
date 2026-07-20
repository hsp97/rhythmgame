using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSong6_Silvia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "chart_hash", "duration_ms", "is_playable", "note_count", "note_count_4", "rarity", "title" },
                values: new object[] { 6, 70m, "hash06", 240000, true, 545, 549, 2, "실비아 테마극장(트릭컬 리바이브 ost)" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 6);
        }
    }
}
