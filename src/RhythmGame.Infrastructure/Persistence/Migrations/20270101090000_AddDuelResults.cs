using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace RhythmGame.Infrastructure.Persistence.Migrations;

// SQL로만 접근하는 친선전 전용 기록이다. 싱글 플레이와 보상 테이블에는 연결하지 않는다.
[DbContext(typeof(RhythmGameDbContext))]
[Migration("20270101090000_AddDuelResults")]
public sealed class AddDuelResults : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE duel_results (
                match_id varchar(32) PRIMARY KEY,
                host_id bigint NOT NULL,
                guest_id bigint NOT NULL,
                song_id integer NOT NULL,
                winner integer NOT NULL CHECK (winner BETWEEN 0 AND 2),
                reason varchar(24) NOT NULL,
                ended_at timestamp with time zone NOT NULL,
                players text NOT NULL
            );
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("duel_results");
    }
}
