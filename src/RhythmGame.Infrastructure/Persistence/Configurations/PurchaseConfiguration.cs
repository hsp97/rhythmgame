using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
    {
        public void Configure(EntityTypeBuilder<Purchase>builder)
        {
            builder.ToTable("purchase");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).HasColumnName("Id").UseIdentityAlwaysColumn();  //pk

            builder.Property(p => p.UserId).HasColumnName("user_id").ValueGeneratedNever();
            builder.Property(p => p.SongId).HasColumnName("song_id").ValueGeneratedNever();
            builder.Property(p => p.Price).HasColumnName("price").HasDefaultValue(0);
            builder.Property(p => p.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(64).IsRequired();

            builder.Property(p => p.CreatedAt).HasColumnName("created_at");

            // 멱등성: 같은 유저가 같은 키로 두 번 구매 못 함
            builder.HasIndex(p => new { p.UserId, p.IdempotencyKey }).IsUnique();

            builder.HasOne<User>().WithMany().HasForeignKey(p => p.UserId);
            builder.HasOne<Song>().WithMany().HasForeignKey(p => p.SongId);

        }
    }
}
