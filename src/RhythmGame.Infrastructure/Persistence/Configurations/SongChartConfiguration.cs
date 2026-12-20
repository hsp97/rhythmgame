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

                SongChart.Create(8, 6, SongDifficulty.Easy, 5, 402, "hash08_6e"),
                SongChart.Create(8, 6, SongDifficulty.Normal, 8, 781, "hash08_6n"),
                SongChart.Create(8, 6, SongDifficulty.Hard, 13, 1300, "hash08_6h"),

                SongChart.Create(8, 4, SongDifficulty.Easy, 5, 375, "hash08_4e"),
                SongChart.Create(8, 4, SongDifficulty.Normal, 9, 693, "hash08_4n"),
                SongChart.Create(8, 4, SongDifficulty.Hard, 14, 1037, "hash08_4h"),

                SongChart.Create(9, 6, SongDifficulty.Easy, 3, 363, "7fd247eb1666297aac444e551759af13e93279c53f2db23aacc2e4f005c73133"),
                SongChart.Create(9, 6, SongDifficulty.Normal, 6, 676, "45ac2944933bef10ae566a134b2a5a1e926dec6e998148ad2d0822e74ec21e24"),
                SongChart.Create(9, 6, SongDifficulty.Hard, 9, 928, "83accd674b18cde8d2d1cb0a2f6d16a9814762b1d779b0393e74e52045c82d48"),

                SongChart.Create(9, 4, SongDifficulty.Easy, 3, 341, "dd05874795f739558e219fd0f4f66816e9be3680c34106b2cbf094d94568deb4"),
                SongChart.Create(9, 4, SongDifficulty.Normal, 5, 582, "041004870f4390f28652438b9dd8f913a65dc92e1e659324c8127f97c9d19ddd"),
                SongChart.Create(9, 4, SongDifficulty.Hard, 8, 862, "db667f9237677e145b51fe931b2f4059e855e29822e7c9b9fac398a9d93a5cb5"),

                SongChart.Create(10, 6, SongDifficulty.Easy, 5, 349, "4376e9804abf3c2ed643fceda02215dc64a0585d3b8c9aaf9cace1ba8a2e7e42"),
                SongChart.Create(10, 6, SongDifficulty.Normal, 8, 637, "e2405b903e796f9826ab0800cd8f4f24dbc5c1832703f37ddd98a1eecd131d80"),
                SongChart.Create(10, 6, SongDifficulty.Hard, 12, 918, "197bf2faa97afbc84b830a16e5f5b240535acfb6155511de01d1f84c04160425"),

                SongChart.Create(10, 4, SongDifficulty.Easy, 4, 330, "a7a4cd650935a9c382818b68432d487576b7ef5b8f6baf7aa1dff87b9eaa68d0"),
                SongChart.Create(10, 4, SongDifficulty.Normal, 7, 585, "7340e0a7d8624d28caacfab15d5a9c1b2e6ac418d1eb80c6b7fffaae20578dc9"),
                SongChart.Create(10, 4, SongDifficulty.Hard, 11, 850, "da713d4d15c7dc17ae911eead106aa158f793271b7737f7c0a1fe4978cd6d41c")
            );
        }
    }
}
