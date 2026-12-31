using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WalkToEndDrumsAndGuitar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "7b22a13a9c549c50e9ae8efbe1b9082e7a0c91a8910ced9d3cc58a5a813c2f41", 913 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "c06935bc08bbce6d02009741273a5e27925c343f67e1b691ea48d4af75e86507", 1128 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "87d05e9865f9360e6ef8db871d448f3dae266150734445344d2ebe0a10546c7a", 930 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
