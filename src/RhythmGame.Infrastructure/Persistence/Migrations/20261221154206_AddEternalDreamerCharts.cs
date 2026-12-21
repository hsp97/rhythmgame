using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEternalDreamerCharts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 5 },
                columns: new[] { "chart_hash", "level", "note_count" },
                values: new object[] { "fa6c67edc5fc77a45223540a00d6ae55234d59b19690a9d1d2c2577ce92f01bf", 5, 437 });

            migrationBuilder.InsertData(
                table: "song_charts",
                columns: new[] { "difficulty", "key_mode", "song_id", "chart_hash", "level", "note_count" },
                values: new object[,]
                {
                    { 3, 4, 5, "dda5c3cf9f30bee366d42215b046bfe0a44e5e334ca98ab71adcfb828d9deebd", 9, 567 },
                    { 3, 6, 5, "d66239413a494587b821a66f2e94c129bcdc610f4f7617f335329e45c0700b97", 10, 610 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 5 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 5 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 5 },
                columns: new[] { "chart_hash", "level", "note_count" },
                values: new object[] { "hash05", 4, 496 });
        }
    }
}
