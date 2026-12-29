using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RechartEliasPianoAndStrings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 11 },
                column: "chart_hash",
                value: "047ca7a25704e0291f47d2b099fcd9c43c434373314c8ac2d63efc93f2ad105b");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 11 },
                column: "chart_hash",
                value: "ea11bbaadd98a06696269ccdc5f990f939d78af5d4221a399dd09eba2a969121");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "839d0ac06d4f5a07136a6512ec7d26666da6e11b82d10b66577ac43c3c1ff7c1", 692 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "f3621710364556d638cf24c7d6ba9e92458f0ec0bbeecb0d42650a761b8bc113", 972 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "ab5b1fb7bc934b2e39f66fcc38811349c726993071ac4113ac1e85fc5524b56c", 380 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "1ece3cfe67664553a5e488bacc6b5486017d1cdbd3fcb3402d5f6cc91c3fe28c", 729 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 11 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "a341bbbcf0b5e3c74a80144b856b367b5a1889142a66fcaa90ac7d40468c99f8", 1026 });
        }
    }
}
