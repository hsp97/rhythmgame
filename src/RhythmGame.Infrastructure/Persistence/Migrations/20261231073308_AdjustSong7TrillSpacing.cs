using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AdjustSong7TrillSpacing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "857133b25cdfdaf65789faaf32281d070c3f79650732a2d0addf5fd36f873312", 432 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "c596b9616263e797ca46fc0e4e300ad87b4ae806c57731cfcbd7bd5851068f98", 526 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "3756fa00041175ef453688229e3f10df157fed89a0e1e10a0c3d84f48fe03633", 407 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 7 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "92b1da272013a3e1c5910b449222c87cd32a2ad5e57e393d2277ca59356a2620", 551 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
