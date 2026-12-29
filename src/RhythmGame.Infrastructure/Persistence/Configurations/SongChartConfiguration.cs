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
                SongChart.Create(1, 6, SongDifficulty.Hard, 9, 841, "478f2d31d7be1a89401691ef85a33d2d783cb6b4d4d3d3db4d689d22a71d5a72"),
                
                SongChart.Create(4, 6, SongDifficulty.Normal, 12, 1751, "a9c7400fdef5a08571295141c85bdb0a2022a7aca8cecdeee52b2e9c46e7c010"),
                SongChart.Create(4, 4, SongDifficulty.Normal, 11, 1263, "c1e662b10fd2723b00343527d9b84bf0d480c9bdacf63298a5fc7de9bf4b6fe4"),
                SongChart.Create(4, 4, SongDifficulty.Hard, 14, 1613, "330d006fb58b5d5a074b94dbb509dbe91b86a2fd5a6867b5b260dcd864c8ea38"),

                SongChart.Create(5, 4, SongDifficulty.Normal, 4, 496, "hash05_4k"),
                SongChart.Create(5, 4, SongDifficulty.Hard, 9, 567, "dda5c3cf9f30bee366d42215b046bfe0a44e5e334ca98ab71adcfb828d9deebd"),
                SongChart.Create(5, 6, SongDifficulty.Normal, 5, 437, "fa6c67edc5fc77a45223540a00d6ae55234d59b19690a9d1d2c2577ce92f01bf"),
                SongChart.Create(5, 6, SongDifficulty.Hard, 10, 610, "d66239413a494587b821a66f2e94c129bcdc610f4f7617f335329e45c0700b97"),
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

                SongChart.Create(10, 6, SongDifficulty.Easy, 5, 433, "a96761199a11fc9387191b1d1b6d72dd98041fe06a2227acb6f0c9badf83b46c"),
                SongChart.Create(10, 6, SongDifficulty.Normal, 8, 726, "e5342ed570ae80f5598a8ed06c16749cf34548befb7bcde40ccfef9dd6415656"),
                SongChart.Create(10, 6, SongDifficulty.Hard, 12, 1017, "d73f6628f7af6774d98eee3ae332a8d94ff2cd5a5e07c53d3b89ef176670d1a7"),

                SongChart.Create(10, 4, SongDifficulty.Easy, 4, 427, "0ee749378c3100a395a86a7256a49235bcbbe922a4581d2db91ae6fd0cf17419"),
                SongChart.Create(10, 4, SongDifficulty.Normal, 7, 676, "9996ba759dc0b47e76e4fecb6241b0d2a67e0b83c42efcff275758c690de1989"),
                SongChart.Create(10, 4, SongDifficulty.Hard, 11, 958, "696f162127a3cbe8aa8081266668b92f232b1e88410f0ab5c50be7900a26d191"),

                SongChart.Create(11, 6, SongDifficulty.Easy, 5, 380, "ab5b1fb7bc934b2e39f66fcc38811349c726993071ac4113ac1e85fc5524b56c"),
                SongChart.Create(11, 6, SongDifficulty.Normal, 8, 729, "1ece3cfe67664553a5e488bacc6b5486017d1cdbd3fcb3402d5f6cc91c3fe28c"),
                SongChart.Create(11, 6, SongDifficulty.Hard, 12, 1026, "a341bbbcf0b5e3c74a80144b856b367b5a1889142a66fcaa90ac7d40468c99f8"),

                SongChart.Create(11, 4, SongDifficulty.Easy, 4, 368, "ea11bbaadd98a06696269ccdc5f990f939d78af5d4221a399dd09eba2a969121"),
                SongChart.Create(11, 4, SongDifficulty.Normal, 7, 692, "839d0ac06d4f5a07136a6512ec7d26666da6e11b82d10b66577ac43c3c1ff7c1"),
                SongChart.Create(11, 4, SongDifficulty.Hard, 11, 972, "f3621710364556d638cf24c7d6ba9e92458f0ec0bbeecb0d42650a761b8bc113")
            );
        }
    }
}
