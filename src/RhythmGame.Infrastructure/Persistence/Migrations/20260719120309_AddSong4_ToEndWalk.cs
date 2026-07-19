using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSong4_ToEndWalk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "chart_hash", "duration_ms", "is_free", "is_playable", "note_count", "note_count_4", "rarity", "title" },
                values: new object[] { 5, 88m, "hash05", 180000, true, true, 496, 496, 1, "Eternal Dreamer (트릭컬 리바이브 ost)" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 5);
        }
    }
}
