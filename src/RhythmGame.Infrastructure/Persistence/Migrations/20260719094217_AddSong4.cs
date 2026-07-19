using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSong4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "chart_hash", "duration_ms", "is_playable", "note_count", "rarity", "title" },
                values: new object[] { 4, 158m, "hash04", 200000, true, 1788, 3, "끝까지 걸어가고 싶어(트릭컬 리바이브 ost)" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 4);
        }
    }
}
