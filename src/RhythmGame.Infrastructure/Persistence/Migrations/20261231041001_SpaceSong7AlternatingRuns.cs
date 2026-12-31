using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SpaceSong7AlternatingRuns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "e17cdd6b101c25fca38ec3e9c5c3675cf3c05d2a41a466dd382502b819c0c042", 434 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "917233f2300c773ece34ed935951fb0f2a4eac4ab34b83b96b89a5b61cf24ad1", 528 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "421efca2d05691b055c7ce390dea7d99a8bf4789f16e4f62ef32bbac41d409ae", 409 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "07a37ffe55b2b86fb4a899b04cdaa416a9cee009faf648c8355b2f1339f167cf", 553 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "hash07_4e", 436 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "hash07_4k", 530 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "hash07_6e", 411 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "hash07", 555 });
        }
    }
}
