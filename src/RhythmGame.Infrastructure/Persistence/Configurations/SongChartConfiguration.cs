using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class SongChartConfiguration : IEntityTypeConfiguration<SongChart>
    {
        public void Configure(EntityTypeBuilder<SongChart> builder) {
            builder.ToTable("song_charts");

            // (곡, 키모드, 난이도) 복합 키
            builder.HasKey(c => new { c.SongId, c.KeyMode, c.Difficulty});
            builder.Property(c => c.SongId).HasColumnName("song_id");
            builder.Property(c => c.KeyMode).HasColumnName("key_mode");

            builder.Property(c => c.Difficulty).HasColumnName("difficulty").HasConversion<int>();  // enum을 int로 저장 (Easy=1, Normal=2, Hard=3)
            builder.Property(c => c.Level).HasColumnName("level").IsRequired();

            builder.Property(c => c.NoteCount).HasColumnName("note_count").IsRequired();

            builder.Property(c => c.ChartHash).HasColumnName("chart_hash").HasMaxLength(64).IsRequired();

            builder.HasOne<Song>()
                   .WithMany(s => s.Charts)
                   .HasForeignKey(c => c.SongId)
                   .OnDelete(DeleteBehavior.Cascade);

            // 시드데이터
            builder.HasData(
                SongChart.Create(1, 6, SongDifficulty.Normal, 6, 559, "hash01"),
                
                SongChart.Create(4, 6, SongDifficulty.Normal, 12, 1751, "hash04"),
                SongChart.Create(4, 4, SongDifficulty.Normal, 11, 1263, "hash04_4n"),
                SongChart.Create(4, 4, SongDifficulty.Hard, 14, 1613, "hash04_4h"),

                SongChart.Create(5, 6, SongDifficulty.Normal, 4, 496, "hash05"),
                SongChart.Create(5, 4, SongDifficulty.Normal, 4, 496, "hash05_4k"),
                SongChart.Create(6, 6, SongDifficulty.Normal, 5, 545, "hash06"),
                SongChart.Create(6, 4, SongDifficulty.Normal, 5, 549, "hash06_4k"),
                SongChart.Create(7, 6, SongDifficulty.Normal, 7, 555, "hash07"),
                SongChart.Create(7, 4, SongDifficulty.Normal, 7, 530, "hash07_4k"),
                SongChart.Create(7, 6, SongDifficulty.Easy, 5, 411, "hash07_6e"),
                SongChart.Create(7, 4, SongDifficulty.Easy, 6, 436, "hash07_4e"),

                SongChart.Create(8, 6, SongDifficulty.Easy, 5, 365, "hash08_6e"),
                SongChart.Create(8, 6, SongDifficulty.Normal, 8, 774, "hash08_6n"),
                SongChart.Create(8, 6, SongDifficulty.Hard, 13, 1233, "hash08_6h"),

                SongChart.Create(8, 4, SongDifficulty.Easy, 5, 365, "hash08_4e"),
                SongChart.Create(8, 4, SongDifficulty.Normal, 9, 774, "hash08_4n"),
                SongChart.Create(8, 4, SongDifficulty.Hard, 14, 1233, "hash08_4h")
            );
        }
    }
}
