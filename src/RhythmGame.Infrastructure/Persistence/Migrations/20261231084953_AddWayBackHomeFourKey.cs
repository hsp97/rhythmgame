using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWayBackHomeFourKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "song_charts",
                columns: new[] { "difficulty", "key_mode", "song_id", "chart_hash", "level", "note_count" },
                values: new object[,]
                {
                    { 2, 4, 1, "83ff988cb32701bfa5b2c124f3c5647c12430106094033cdc7647ac71376d7a1", 7, 681 },
                    { 3, 4, 1, "e109904395c90c8a4497edd0c604368ff7936f48e08d193f38f6419b4364bdc5", 11, 986 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 2, 4, 1 });

            migrationBuilder.DeleteData(
                table: "song_charts",
                keyColumns: new[] { "difficulty", "key_mode", "song_id" },
                keyValues: new object[] { 3, 4, 1 });
        }
    }
}
