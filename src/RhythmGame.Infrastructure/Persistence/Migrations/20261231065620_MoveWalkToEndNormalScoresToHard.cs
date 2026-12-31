using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhythmGame.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MoveWalkToEndNormalScoresToHard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 이 시점에 존재하는 Normal 플레이만 보관한다. 반올림 결과로 원본을 역산할 수 없다.
            migrationBuilder.Sql("""
                CREATE TABLE walk_to_end_normal_score_backup AS
                SELECT id AS score_id, key_mode, score_value, perfect, great, good, miss, max_combo
                FROM scores
                WHERE song_id = 4 AND key_mode IN (4, 6) AND difficulty = 2
                  AND least(perfect, great, good, miss, max_combo) >= 0
                  AND perfect::bigint + great + good + miss > 0;

                ALTER TABLE walk_to_end_normal_score_backup
                    ADD PRIMARY KEY (score_id),
                    ADD FOREIGN KEY (score_id) REFERENCES scores (id) ON DELETE CASCADE;

                -- Normal의 채보 버전마다 노트 수가 다르므로 각 플레이의 판정 합을 분모로 사용한다.
                WITH plays AS (
                    SELECT b.*, c.note_count AS target,
                           b.perfect::numeric + b.great + b.good AS hits
                    FROM walk_to_end_normal_score_backup b
                    JOIN song_charts c ON c.song_id = 4 AND c.key_mode = b.key_mode AND c.difficulty = 3
                ), scaled AS (
                    SELECT *,
                           round(max_combo::numeric * target / (hits + miss))::int AS combo,
                           round(miss::numeric * target / (hits + miss))::int AS scaled_miss
                    FROM plays
                ), judgements AS (
                    -- 미스가 정확히 절반이면 클리어다. 홀수 노트로 바뀌어도 성공 여부를 유지한다.
                    SELECT *,
                           CASE WHEN miss = 0 THEN 0
                                WHEN hits = 0 THEN target
                                WHEN miss <= hits THEN greatest(1, least(target / 2, scaled_miss))
                                ELSE least(target - 1, greatest(target / 2 + 1, scaled_miss))
                           END AS new_miss
                    FROM scaled
                ), distributed AS (
                    -- 누적 판정 수를 반올림하고 차를 구해 네 판정 합을 정확히 맞춘다.
                    SELECT score_id, new_miss, combo, target - new_miss AS new_hits,
                           coalesce(round(perfect::numeric * (target - new_miss) / nullif(hits, 0)), 0)::int AS new_perfect,
                           coalesce(round((perfect::numeric + great) * (target - new_miss) / nullif(hits, 0)), 0)::int AS perfect_great
                    FROM judgements
                )
                UPDATE scores s
                SET difficulty = 3,
                    perfect = d.new_perfect,
                    great = d.perfect_great - d.new_perfect,
                    good = d.new_hits - d.perfect_great,
                    miss = d.new_miss,
                    -- 미스가 m개면 성공 노트는 최대 m+1개의 연속 구간으로 나뉜다.
                    max_combo = least(d.new_hits, greatest(d.combo, ceil(d.new_hits::numeric / (d.new_miss + 1))::int)),
                    score_value = 300 * d.new_perfect + 200 * (d.perfect_great - d.new_perfect)
                                + 100 * (d.new_hits - d.perfect_great)
                FROM distributed d
                WHERE s.id = d.score_id;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE scores s
                SET difficulty = 2, score_value = b.score_value, perfect = b.perfect,
                    great = b.great, good = b.good, miss = b.miss, max_combo = b.max_combo
                FROM walk_to_end_normal_score_backup b
                WHERE s.id = b.score_id;

                DROP TABLE walk_to_end_normal_score_backup;
                """);
        }
    }
}
