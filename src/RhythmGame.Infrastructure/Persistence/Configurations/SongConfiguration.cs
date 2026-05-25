using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class SongConfiguration : IEntityTypeConfiguration<Song>
    {
        public void Configure(EntityTypeBuilder<Song> builder)
        {
            builder.ToTable("songs");

            builder.HasKey(s => s.Id);

            builder.Property(s=>s.Id).HasColumnName("id").UseIdentityAlwaysColumn();

            builder.Property(s => s.Title).HasColumnName("title").HasMaxLength(100).IsRequired();

            builder.Property(s => s.Bpm).HasColumnName("bpm").HasPrecision(6, 2);

            builder.Property(s => s.DurationMs).HasColumnName("duration_ms").IsRequired();

            builder.Property(s => s.NoteCount).HasColumnName("note_count").IsRequired();

            builder.Property(s => s.ChartHash).HasColumnName("chart_hash").HasMaxLength(64).IsRequired();

            builder.Property(s => s.IsFree).HasColumnName("is_free").HasDefaultValue(false);

            builder.Property(s => s.Rarity).HasColumnName("rarity").HasConversion<int>();  // enum을 int로 저장 (R=1, SR=2, SSR=3)

            builder.Property(s => s.IsPlayable).HasColumnName("is_playable").HasDefaultValue(false);


            // 시드 데이터 — 곡 15개 (기준 데이터)
            builder.HasData(
                Song.Seed(1, "Beginner's Melody", 120, 180000, 320, "hash01", true, SongRarity.R, true),
                Song.Seed(2, "First Step", 110, 175000, 300, "hash02", true, SongRarity.R, true),
                Song.Seed(3, "Pixel Dance", 140, 190000, 410, "hash03", false, SongRarity.R, true),
                Song.Seed(4, "Neon Run", 150, 200000, 450, "hash04", false, SongRarity.R, true),
                Song.Seed(5, "Cloud Hopper", 128, 185000, 360, "hash05", false, SongRarity.R, true),
                Song.Seed(6, "Sunset Drive", 132, 188000, 370, "hash06", false, SongRarity.R, false),
                Song.Seed(7, "Morning Dew", 100, 170000, 280, "hash07", false, SongRarity.R, false),
                Song.Seed(8, "Lazy River", 95, 165000, 260, "hash08", false, SongRarity.R, false),
                Song.Seed(9, "Quiet Town", 105, 172000, 290, "hash09", false, SongRarity.R, false),
                Song.Seed(10, "Electric Pulse", 160, 195000, 470, "hash10", false, SongRarity.SR, false),
                Song.Seed(11, "Crimson Sky", 155, 192000, 440, "hash11", false, SongRarity.SR, false),
                Song.Seed(12, "Frozen Heart", 148, 187000, 420, "hash12", false, SongRarity.SR, false),
                Song.Seed(13, "Thunder Strike", 170, 205000, 510, "hash13", false, SongRarity.SR, false),
                Song.Seed(14, "Galaxy Express", 165, 198000, 480, "hash14", false, SongRarity.SR, false),
                Song.Seed(15, "Eternal Legend", 180, 210000, 560, "hash15", false, SongRarity.SSR, false)
            );
        }
    }
}
