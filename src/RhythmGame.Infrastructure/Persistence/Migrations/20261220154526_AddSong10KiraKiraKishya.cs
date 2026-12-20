using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSong10KiraKiraKishya : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "songs",
                columns: new[] { "id", "bpm", "duration_ms", "is_playable", "rarity", "title" },
                values: new object[] { 10, 170m, 129289, true, 2, "Kira Kira ☆ Kishya" });

            migrationBuilder.InsertData(
                table: "song_charts",
                columns: new[] { "difficulty", "key_mode", "song_id", "chart_hash", "level", "note_count" },
                values: new object[,]
                {
                    { 1, 4, 10, "a7a4cd650935a9c382818b68432d487576b7ef5b8f6baf7aa1dff87b9eaa68d0", 4, 330 },
                    { 2, 4, 10, "7340e0a7d8624d28caacfab15d5a9c1b2e6ac418d1eb80c6b7fffaae20578dc9", 7, 585 },
                    { 3, 4, 10, "da713d4d15c7dc17ae911eead106aa158f793271b7737f7c0a1fe4978cd6d41c", 11, 850 },
                    { 1, 6, 10, "4376e9804abf3c2ed643fceda02215dc64a0585d3b8c9aaf9cace1ba8a2e7e42", 5, 349 },
                    { 2, 6, 10, "e2405b903e796f9826ab0800cd8f4f24dbc5c1832703f37ddd98a1eecd131d80", 8, 637 },
                    { 3, 6, 10, "197bf2faa97afbc84b830a16e5f5b240535acfb6155511de01d1f84c04160425", 12, 918 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 10 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 10 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 10 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 10 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 10 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 10 });

            migrationBuilder.DeleteData(
                table: "songs",
                keyColumn: "id",
                keyValue: 10);
        }
    }
}
