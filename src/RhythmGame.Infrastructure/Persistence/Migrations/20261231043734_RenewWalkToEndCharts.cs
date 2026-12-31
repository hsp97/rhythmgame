using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenewWalkToEndCharts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "8877f6c368ba91f779982f491e947409944590adda3e9c6345ebac10284473d6", 837 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "f29e5eb8fffee6a14799ec68411b78cb515864774fd6c68b32fbd3ad0f95d784", 1137 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "539894bf2c14eb6f2b634d67b4d0ac86a3b1c7eceb10004fa3d518c7e244bcb7", 846 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "c1e662b10fd2723b00343527d9b84bf0d480c9bdacf63298a5fc7de9bf4b6fe4", 1263 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "330d006fb58b5d5a074b94dbb509dbe91b86a2fd5a6867b5b260dcd864c8ea38", 1613 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "a9c7400fdef5a08571295141c85bdb0a2022a7aca8cecdeee52b2e9c46e7c010", 1751 });
        }
    }
}
