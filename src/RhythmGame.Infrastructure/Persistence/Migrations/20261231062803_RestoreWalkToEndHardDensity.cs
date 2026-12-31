using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RestoreWalkToEndHardDensity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "5a3e8b22604e5ea8f432de661f8eaa86c8ba7ad469a796e78200e03b1170a306", 1362 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "743a1ac2144938183eabec2df9aca16ba7079f557f98cff0ff77e6ac7e9c9c05", 1437 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "9c382c3ecd64e7befa55cb8f0f88ce07ed905ccaf607ee02ea87ece9612ef16f", 1131 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "017beac615cf7d7aa019137343ecef16a5bcbd8a61793fe7f8c77a2b74fd59b1", 1192 });
        }
    }
}
