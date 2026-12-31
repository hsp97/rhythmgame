using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WalkToEndFixedTrills : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "a1260260fba6460f8a4b0a2f427b7769c26996283128466d5e869ab34c7afd4d", 923 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "eb9b3c38002fc9577a6964d234068b523bb4e4c2ac60758391e8ef19d29222da", 1125 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 4 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "08fc4938d863091fa083db5372b8c07e7ad71849c56b9cf99dfe76ab96bed0f4", 937 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
