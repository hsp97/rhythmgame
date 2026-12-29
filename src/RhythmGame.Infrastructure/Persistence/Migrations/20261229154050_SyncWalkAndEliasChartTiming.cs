using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SyncWalkAndEliasChartTiming : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 4 },
                column: "chart_hash",
                value: "c1e662b10fd2723b00343527d9b84bf0d480c9bdacf63298a5fc7de9bf4b6fe4");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 4 },
                column: "chart_hash",
                value: "330d006fb58b5d5a074b94dbb509dbe91b86a2fd5a6867b5b260dcd864c8ea38");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 4 },
                column: "chart_hash",
                value: "a9c7400fdef5a08571295141c85bdb0a2022a7aca8cecdeee52b2e9c46e7c010");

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
                column: "chart_hash",
                value: "839d0ac06d4f5a07136a6512ec7d26666da6e11b82d10b66577ac43c3c1ff7c1");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 11 },
                column: "chart_hash",
                value: "f3621710364556d638cf24c7d6ba9e92458f0ec0bbeecb0d42650a761b8bc113");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 11 },
                column: "chart_hash",
                value: "ab5b1fb7bc934b2e39f66fcc38811349c726993071ac4113ac1e85fc5524b56c");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 11 },
                column: "chart_hash",
                value: "1ece3cfe67664553a5e488bacc6b5486017d1cdbd3fcb3402d5f6cc91c3fe28c");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 11 },
                column: "chart_hash",
                value: "a341bbbcf0b5e3c74a80144b856b367b5a1889142a66fcaa90ac7d40468c99f8");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 4 },
                column: "chart_hash",
                value: "hash04_4n");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 4 },
                column: "chart_hash",
                value: "hash04_4h");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 4 },
                column: "chart_hash",
                value: "hash04");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 11 },
                column: "chart_hash",
                value: "bbf9abf9fd21a370aab966fc92dfc00022ca800a751f36d3037a57cdcbe843b1");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 11 },
                column: "chart_hash",
                value: "abab05bfd544d531abe21a4cad8331cbd5b4ac05bf00d95010a21b26169d8464");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 11 },
                column: "chart_hash",
                value: "b7fa033ff43e1d8f6614f68f0a0859ffc445b945603c4ad6f78756efa4ea6c71");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 11 },
                column: "chart_hash",
                value: "db77d7215e05ce9d735fb63c5a9c9e931c27923165b4afc6d285177979e9ec4f");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 11 },
                column: "chart_hash",
                value: "5e724a41ddc445286fb4512a4699e414aa43e0a6516800d41ddca3809173bdab");

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 11 },
                column: "chart_hash",
                value: "d775b41ef9930e929788d1e9bee39135e4f43a1e5d56de4c44edc9ff97127714");
        }
    }
}
