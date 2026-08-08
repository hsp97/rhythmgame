using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class ScoreConfiguration : IEntityTypeConfiguration<Score>
    {
        public void Configure(EntityTypeBuilder<Score> builder)
        {
            builder.ToTable("scores");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).HasColumnName("id").UseIdentityAlwaysColumn();

            builder.Property(s => s.UserId).HasColumnName("user_id");
            builder.Property(s => s.SongId).HasColumnName("song_id");
            builder.Property(s => s.ScoreValue).HasColumnName("score_value");
            builder.Property(s => s.Perfect).HasColumnName("perfect");

            builder.Property(s => s.Great).HasColumnName("great");
            builder.Property(s => s.Good).HasColumnName("good");
            builder.Property(s => s.Miss).HasColumnName("miss");
            builder.Property(s => s.MaxCombo).HasColumnName("max_combo");
            builder.Property(s => s.KeyMode).HasColumnName("key_mode").HasDefaultValue(6);
            builder.Property(s => s.CreatedAt).HasColumnName("created_at");

            // 난이도 도입 이전 기록은 전부 Normal(=2)로. 기본값이 그 역할을 한다.
            builder.Property(s => s.Difficulty).
                HasColumnName("difficulty").
                HasConversion<int>().
                HasDefaultValue(SongDifficulty.Normal);

            // 랭킹용 인덱스: (SongId, KeyMode, Difficulty 오름차순, ScoreValue 내림차순)
            // Redis ZSET이 유실돼도 이 인덱스로 키모드,난이도별 리더보드를 그대로 재구축
            builder.HasIndex(s => new { s.SongId, s.KeyMode, s.Difficulty, s.ScoreValue })
                   .HasDatabaseName("idx_song_keymode_difficulty_score")
                   .IsDescending(false, false, false, true);

            builder.HasOne<User>().WithMany().HasForeignKey(s => s.UserId);
            builder.HasOne<Song>().WithMany().HasForeignKey(s => s.SongId);
        }
    }
}
