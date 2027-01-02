using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSong12EliasFrontierExCrayonKnight : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "duration_ms", "is_playable", "rarity", "title" },
                values: new object[] { 12, 108m, 129600, true, 3, "엘리아스 프론티어 - Ex-CrayonKnight" });

            migrationBuilder.InsertData(
                table: "song_charts",
                columns: new[] { "difficulty", "key_mode", "song_id", "chart_hash", "level", "note_count" },
                values: new object[,]
                {
                    { 1, 4, 12, "3d992750c524bb28ed8eab75d82ecc502c00e06f4207a2808d5d15759be59d75", 5, 448 },
                    { 2, 4, 12, "a48f7d44117c26c4385172aa67facd7a4628ae18756fa7b43fa132aa126fc6a6", 10, 822 },
                    { 3, 4, 12, "2eba25ab24b35044f02c9d32ec23d3778c03c881a9eedd7df8e314800b571af9", 15, 1112 },
                    { 1, 6, 12, "2c1b922c1e7eab4156380555120a52299bf69f650bcb7b3cd11544189508d526", 5, 461 },
                    { 2, 6, 12, "790e9d3bb29f8967c97292c58d68a50a6fa9540c600e133b9032d07af44b6c4c", 10, 836 },
                    { 3, 6, 12, "1ca67f3c3e4ec86df8995366a7b4a7efb483709cc4309fb35cc6ba8abe14ceac", 15, 1139 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 직전 AddDuelResults에는 모델 정보가 없어 EF가 열 형식을 찾지 못한다. 되돌릴 수 있도록 직접 지정한다.
            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyColumnTypes: new[] { "integer", "integer", "integer" },
                keyValues: new object[] { 1, 4, 12 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyColumnTypes: new[] { "integer", "integer", "integer" },
                keyValues: new object[] { 2, 4, 12 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyColumnTypes: new[] { "integer", "integer", "integer" },
                keyValues: new object[] { 3, 4, 12 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyColumnTypes: new[] { "integer", "integer", "integer" },
                keyValues: new object[] { 1, 6, 12 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyColumnTypes: new[] { "integer", "integer", "integer" },
                keyValues: new object[] { 2, 6, 12 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyColumnTypes: new[] { "integer", "integer", "integer" },
                keyValues: new object[] { 3, 6, 12 });

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyColumnType: "integer",
                keyValue: 12);
        }
    }
}
