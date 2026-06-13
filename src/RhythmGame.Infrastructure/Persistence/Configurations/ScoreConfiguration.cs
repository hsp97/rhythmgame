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
            builder.Property(s => s.CreatedAt).HasColumnName("created_at");

            // 랭킹용 인덱스: (SongId 오름차순, ScoreValue 내림차순)
            builder.HasIndex(s => new { s.SongId, s.ScoreValue }).HasDatabaseName("idx_song_score").IsDescending(false, true);

            builder.HasOne<User>().WithMany().HasForeignKey(s => s.UserId);
            builder.HasOne<Song>().WithMany().HasForeignKey(s => s.SongId);
        }
    }
}
