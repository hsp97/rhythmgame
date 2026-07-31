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

            builder.Property(s => s.NoteCount).HasColumnName("note_count").IsRequired();

            builder.Property(s => s.ChartHash).HasColumnName("chart_hash").HasMaxLength(64).IsRequired();   // 치트 방지용 (현재는 사용 x, 차후 채보 버전 체크용으로 사용)

            builder.Property(s => s.IsFree).HasColumnName("is_free").HasDefaultValue(false);

            builder.Property(s => s.Rarity).HasColumnName("rarity").HasConversion<int>();  // enum을 int로 저장 (R=1, SR=2, SSR=3)

            builder.Property(s => s.IsPlayable).HasColumnName("is_playable").HasDefaultValue(false);

            builder.Property(s => s.NoteCount4).HasColumnName("note_count_4").HasDefaultValue(0);


            // 시드 데이터 — 곡 3개 (기준 데이터)
            builder.HasData(
                Song.Seed(1, "집으로 가는 길(트릭컬 리바이브 ost)", 120, 128000, 559, "hash01", true, SongRarity.R, true),
                // Song.Seed(2, "MAESTRO THEME (TFT OST)", 110, 153000, 1034, "hash02", true, SongRarity.R, true),
                // Song.Seed(3, "Siver Scrapes (LoL OST)", 140, 186000, 1197, "hash03", false, SongRarity.SSR, true),
                Song.Seed(4, "끝까지 걸어가고 싶어(트릭컬 리바이브 ost)", 158, 183000, 1788, "hash04", false, SongRarity.SSR, true, 0),
                Song.Seed(5, "Eternal Dreamer (트릭컬 리바이브 ost)", 88, 108000, 496, "hash05", true, SongRarity.R, true, 496),
                Song.Seed(6, "실비아 테마극장(트릭컬 리바이브 ost)", 70, 208000, 545, "hash06", false, SongRarity.R, true, 549),
                Song.Seed(7, "본 교관은 교주에게 실망했다. (트릭컬 리바이브 ost)", 128, 75000, 558, "hash07", false, SongRarity.SR, true, 530)
            );
        }
    }
}
