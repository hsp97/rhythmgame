using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WalkToEndHardCharts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "9c382c3ecd64e7befa55cb8f0f88ce07ed905ccaf607ee02ea87ece9612ef16f", 1131 });

            migrationBuilder.InsertData(
                table: "song_charts",
                columns: new[] { "difficulty", "key_mode", "song_id", "chart_hash", "level", "note_count" },
                values: new object[] { 3, 6, 4, "017beac615cf7d7aa019137343ecef16a5bcbd8a61793fe7f8c77a2b74fd59b1", 15, 1192 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 4 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "eb9b3c38002fc9577a6964d234068b523bb4e4c2ac60758391e8ef19d29222da", 1125 });
        }
    }
}
