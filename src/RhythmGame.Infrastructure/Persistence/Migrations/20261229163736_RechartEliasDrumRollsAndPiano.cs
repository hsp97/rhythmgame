using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RechartEliasDrumRollsAndPiano : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "d9c1bd33750e53f95de3cb97db2bc8f40db24609ce05cc04b267917188302587", 401 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "7a79a3d8229778fbeaf77abcaecc14020c3b28f25abec2bdb8e7ee23f198d62b", 748 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "b64888b60b15797f426081476872afc02c6552763a50279b602a89c7264d6ece", 943 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "f792b094faac5ac816b12bde7e17a16878275b8d421cd35b6d22f46dc17e5243", 411 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "58613383c4980160cf1d856ab1874fd908e4002cd3f3032405b3d98867d763f2", 754 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "f2193a7ef7b4b962bcbe58d643f72ca6e45af97eb5387b559e4a18a62bebc032", 948 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "047ca7a25704e0291f47d2b099fcd9c43c434373314c8ac2d63efc93f2ad105b", 368 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "3e7568ada5f606e224955f8b09d7d04c68c2ad366298ae2dc37f1a8c3541306c", 671 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "f0e7a2932c8a67ac2d24db0d10cf5c6d2ce3dfb82f039caca3856ca8c2b339d0", 916 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "b1bd3866e2dc77266fbd6983312f19aca1a5a715f31e5cbac4736581d1df0fa0", 378 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "33a7539584fd82a5b7b5b273c016369e371158ba98a8ed2e836153640e59773a", 683 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "be60645a2e1bd778028b5cc3017bc496fbd5f649e4d313631274fc92e485ee4b", 922 });
        }
    }
}
