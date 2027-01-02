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
                SongChart.Create(1, 4, SongDifficulty.Normal, 7, 681, "83ff988cb32701bfa5b2c124f3c5647c12430106094033cdc7647ac71376d7a1"),
                SongChart.Create(1, 4, SongDifficulty.Hard, 11, 986, "e109904395c90c8a4497edd0c604368ff7936f48e08d193f38f6419b4364bdc5"),
                
                SongChart.Create(4, 6, SongDifficulty.Normal, 12, 937, "08fc4938d863091fa083db5372b8c07e7ad71849c56b9cf99dfe76ab96bed0f4"),
                SongChart.Create(4, 4, SongDifficulty.Normal, 11, 923, "a1260260fba6460f8a4b0a2f427b7769c26996283128466d5e869ab34c7afd4d"),
                SongChart.Create(4, 4, SongDifficulty.Hard, 14, 1362, "5a3e8b22604e5ea8f432de661f8eaa86c8ba7ad469a796e78200e03b1170a306"),
                SongChart.Create(4, 6, SongDifficulty.Hard, 15, 1437, "743a1ac2144938183eabec2df9aca16ba7079f557f98cff0ff77e6ac7e9c9c05"),

                SongChart.Create(5, 4, SongDifficulty.Normal, 4, 496, "hash05_4k"),
                SongChart.Create(5, 4, SongDifficulty.Hard, 9, 567, "dda5c3cf9f30bee366d42215b046bfe0a44e5e334ca98ab71adcfb828d9deebd"),
                SongChart.Create(5, 6, SongDifficulty.Normal, 5, 437, "fa6c67edc5fc77a45223540a00d6ae55234d59b19690a9d1d2c2577ce92f01bf"),
                SongChart.Create(5, 6, SongDifficulty.Hard, 10, 610, "d66239413a494587b821a66f2e94c129bcdc610f4f7617f335329e45c0700b97"),
                SongChart.Create(6, 6, SongDifficulty.Normal, 5, 545, "hash06"),
                SongChart.Create(6, 4, SongDifficulty.Normal, 5, 549, "hash06_4k"),
                SongChart.Create(7, 6, SongDifficulty.Normal, 10, 551, "92b1da272013a3e1c5910b449222c87cd32a2ad5e57e393d2277ca59356a2620"),
                SongChart.Create(7, 4, SongDifficulty.Normal, 10, 526, "c596b9616263e797ca46fc0e4e300ad87b4ae806c57731cfcbd7bd5851068f98"),
                SongChart.Create(7, 6, SongDifficulty.Easy, 5, 407, "3756fa00041175ef453688229e3f10df157fed89a0e1e10a0c3d84f48fe03633"),
                SongChart.Create(7, 4, SongDifficulty.Easy, 6, 432, "857133b25cdfdaf65789faaf32281d070c3f79650732a2d0addf5fd36f873312"),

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

                SongChart.Create(11, 6, SongDifficulty.Easy, 5, 411, "f792b094faac5ac816b12bde7e17a16878275b8d421cd35b6d22f46dc17e5243"),
                SongChart.Create(11, 6, SongDifficulty.Normal, 8, 754, "58613383c4980160cf1d856ab1874fd908e4002cd3f3032405b3d98867d763f2"),
                SongChart.Create(11, 6, SongDifficulty.Hard, 12, 948, "f2193a7ef7b4b962bcbe58d643f72ca6e45af97eb5387b559e4a18a62bebc032"),

                SongChart.Create(11, 4, SongDifficulty.Easy, 4, 401, "d9c1bd33750e53f95de3cb97db2bc8f40db24609ce05cc04b267917188302587"),
                SongChart.Create(11, 4, SongDifficulty.Normal, 7, 748, "7a79a3d8229778fbeaf77abcaecc14020c3b28f25abec2bdb8e7ee23f198d62b"),
                SongChart.Create(11, 4, SongDifficulty.Hard, 11, 943, "b64888b60b15797f426081476872afc02c6552763a50279b602a89c7264d6ece"),

                SongChart.Create(12, 6, SongDifficulty.Easy, 5, 461, "2c1b922c1e7eab4156380555120a52299bf69f650bcb7b3cd11544189508d526"),
                SongChart.Create(12, 6, SongDifficulty.Normal, 10, 836, "790e9d3bb29f8967c97292c58d68a50a6fa9540c600e133b9032d07af44b6c4c"),
                SongChart.Create(12, 6, SongDifficulty.Hard, 15, 1139, "1ca67f3c3e4ec86df8995366a7b4a7efb483709cc4309fb35cc6ba8abe14ceac"),

                SongChart.Create(12, 4, SongDifficulty.Easy, 5, 448, "3d992750c524bb28ed8eab75d82ecc502c00e06f4207a2808d5d15759be59d75"),
                SongChart.Create(12, 4, SongDifficulty.Normal, 10, 822, "a48f7d44117c26c4385172aa67facd7a4628ae18756fa7b43fa132aa126fc6a6"),
                SongChart.Create(12, 4, SongDifficulty.Hard, 15, 1112, "2eba25ab24b35044f02c9d32ec23d3778c03c881a9eedd7df8e314800b571af9")
            );
        }
    }
}
