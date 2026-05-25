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


        }
    }
}
