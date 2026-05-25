using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGachaSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "price",
                table: "songs");

            migrationBuilder.AddColumn<bool>(
                name: "is_playable",
                table: "songs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "rarity",
                table: "songs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "gacha_pulls",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    song_id = table.Column<int>(type: "integer", nullable: false),
                    coin_cost = table.Column<int>(type: "integer", nullable: false),
                    was_duplicate = table.Column<bool>(type: "boolean", nullable: false),
                    refunded_coin = table.Column<int>(type: "integer", nullable: false),
                    idempotency_key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gacha_pulls", x => x.id);
                    table.ForeignKey(
                        name: "FK_gacha_pulls_songs_song_id",
                        column: x => x.song_id,
                        principalTable: "songs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_gacha_pulls_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pity_counters",
                columns: table => new
                {
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    points = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    version = table.Column<int>(type: "integer", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pity_counters", x => x.user_id);
                    table.CheckConstraint("ck_pity_points_nonneg", "points >= 0");
                    table.ForeignKey(
                        name: "FK_pity_counters_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_gacha_pulls_song_id",
                table: "gacha_pulls",
                column: "song_id");

            migrationBuilder.CreateIndex(
                name: "IX_gacha_pulls_user_id_idempotency_key",
                table: "gacha_pulls",
                columns: new[] { "user_id", "idempotency_key" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "gacha_pulls");

            migrationBuilder.DropTable(
                name: "pity_counters");

            migrationBuilder.DropColumn(
                name: "is_playable",
                table: "songs");

            migrationBuilder.DropColumn(
                name: "rarity",
                table: "songs");

            migrationBuilder.AddColumn<int>(
                name: "price",
                table: "songs",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
