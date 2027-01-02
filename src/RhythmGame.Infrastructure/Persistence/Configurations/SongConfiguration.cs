using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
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

            builder.Property(s => s.IsFree).HasColumnName("is_free").HasDefaultValue(false);

            builder.Property(s => s.Rarity).HasColumnName("rarity").HasConversion<int>();  // enum을 int로 저장 (R=1, SR=2, SSR=3)

            builder.Property(s => s.IsPlayable).HasColumnName("is_playable").HasDefaultValue(false);

            // 시드 데이터
            builder.HasData(
                Song.Seed(1, "집으로 가는 길(트릭컬 리바이브 ost)", 88, 170040, true, SongRarity.R, true),
                // Song.Seed(2, "MAESTRO THEME (TFT OST)", 110, 153000, true, SongRarity.R, true),
                // Song.Seed(3, "Siver Scrapes (LoL OST)", 140, 186000, false, SongRarity.SSR, true),
                Song.Seed(4, "끝까지 걸어가고 싶어(트릭컬 리바이브 ost)", 160, 180088, false, SongRarity.SSR, true),
                Song.Seed(5, "Eternal Dreamer (트릭컬 리바이브 ost)", 85, 103680, true, SongRarity.R, true),
                Song.Seed(6, "실비아 테마극장(트릭컬 리바이브 ost)", 70, 205855, false, SongRarity.R, true),
                Song.Seed(7, "본 교관은 교주에게 실망했다. (트릭컬 리바이브 ost)", 180, 70170, false, SongRarity.SR, true),
                Song.Seed(8, "트릭컬 메인 브금. (트릭컬 리바이브 ost)", 156, 124136, false, SongRarity.SR, true),
                Song.Seed(9, "마음 닿은 봄 (Full ver.)", 76, 232153, false, SongRarity.SR, true),
                Song.Seed(10, "Kira Kira ☆ Kishya", 170, 129289, false, SongRarity.SR, true),
                Song.Seed(11, "엘리아스 프론티어 - 죽음", 150, 140267, false, SongRarity.SSR, true),
                Song.Seed(12, "엘리아스 프론티어 - Ex-CrayonKnight", 108, 129600, false, SongRarity.SSR, true)
            );

        }
    }
}
