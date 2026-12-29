using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWayBackHome6KeyHard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "song_charts",
                columns: new[] { "difficulty", "key_mode", "song_id", "chart_hash", "level", "note_count" },
                values: new object[] { 3, 6, 1, "478f2d31d7be1a89401691ef85a33d2d783cb6b4d4d3d3db4d689d22a71d5a72", 9, 841 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 1 });
        }
    }
}
