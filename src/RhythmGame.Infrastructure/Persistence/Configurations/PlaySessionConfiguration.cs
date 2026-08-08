using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class PlaySessionConfiguration : IEntityTypeConfiguration<PlaySession>
    {

        public void Configure(EntityTypeBuilder<PlaySession> builder)
        {
            builder.ToTable("play_sessions");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).HasColumnName("id").UseIdentityAlwaysColumn();

            builder.Property(p => p.UserId).HasColumnName("user_id");
            builder.Property(p => p.SongId).HasColumnName("song_id");

            builder.Property(p => p.KeyMode).HasColumnName("key_mode").HasDefaultValue(6);
            builder.Property(p => p.Difficulty).HasColumnName("difficulty").HasConversion<int>().HasDefaultValue(SongDifficulty.Normal);

            builder.Property(p => p.SessionToken).HasColumnName("session_token");
            builder.Property(p => p.RewardClaimed).HasColumnName("reward_claimed");

            builder.Property(p => p.StartedAt).HasColumnName("started_at");
            builder.Property(p => p.ExpiresAt).HasColumnName("expires_at");

            builder.HasIndex(p => p.SessionToken).IsUnique();
            builder.HasOne<User>().WithMany().HasForeignKey(p => p.UserId);
            builder.HasOne<Song>().WithMany().HasForeignKey(p => p.SongId);
        }
    }
}
