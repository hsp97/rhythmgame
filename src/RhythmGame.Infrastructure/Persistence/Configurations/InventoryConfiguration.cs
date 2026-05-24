using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {
            builder.ToTable("inventory");

            // 복합키
            builder.HasKey(i => new {  i.UserId, i.SongId});

            builder.Property(i => i.UserId).HasColumnName("user_id");
            builder.Property(i => i.SongId).HasColumnName("song_id");
            builder.Property(i => i.AcquiredAt).HasColumnName("acquired_at");

            builder.HasOne<User>().WithMany().HasForeignKey(i => i.UserId);
            builder.HasOne<Song>().WithMany().HasForeignKey(i => i.SongId);
        }
    }
}
