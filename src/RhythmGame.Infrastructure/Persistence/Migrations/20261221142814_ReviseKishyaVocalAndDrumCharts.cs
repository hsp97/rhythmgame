using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ReviseKishyaVocalAndDrumCharts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "0ee749378c3100a395a86a7256a49235bcbbe922a4581d2db91ae6fd0cf17419", 427 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "9996ba759dc0b47e76e4fecb6241b0d2a67e0b83c42efcff275758c690de1989", 676 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "696f162127a3cbe8aa8081266668b92f232b1e88410f0ab5c50be7900a26d191", 958 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "a96761199a11fc9387191b1d1b6d72dd98041fe06a2227acb6f0c9badf83b46c", 433 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "e5342ed570ae80f5598a8ed06c16749cf34548befb7bcde40ccfef9dd6415656", 726 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "d73f6628f7af6774d98eee3ae332a8d94ff2cd5a5e07c53d3b89ef176670d1a7", 1017 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 4, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "a7a4cd650935a9c382818b68432d487576b7ef5b8f6baf7aa1dff87b9eaa68d0", 330 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "7340e0a7d8624d28caacfab15d5a9c1b2e6ac418d1eb80c6b7fffaae20578dc9", 585 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "da713d4d15c7dc17ae911eead106aa158f793271b7737f7c0a1fe4978cd6d41c", 850 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 1, 6, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "4376e9804abf3c2ed643fceda02215dc64a0585d3b8c9aaf9cace1ba8a2e7e42", 349 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 6, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "e2405b903e796f9826ab0800cd8f4f24dbc5c1832703f37ddd98a1eecd131d80", 637 });

            migrationBuilder.UpdateData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 6, 10 },
                columns: new[] { "chart_hash", "note_count" },
                values: new object[] { "197bf2faa97afbc84b830a16e5f5b240535acfb6155511de01d1f84c04160425", 918 });
        }
    }
}
