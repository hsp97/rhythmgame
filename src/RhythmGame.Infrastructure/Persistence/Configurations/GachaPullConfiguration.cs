using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class GachaPullConfiguration : IEntityTypeConfiguration<GachaPull>
    {
        public void Configure(EntityTypeBuilder<GachaPull> builder)
        {
            builder.ToTable("gacha_pulls");

            builder.HasKey(g => g.Id);
            builder.Property(g => g.Id).HasColumnName("id").UseIdentityAlwaysColumn();

            builder.Property(g => g.UserId).HasColumnName("user_id");

            builder.Property(g => g.SongId).HasColumnName("song_id");
            builder.Property(g => g.CoinCost).HasColumnName("coin_cost");
            builder.Property(g => g.WasDuplicate).HasColumnName("was_duplicate");
            builder.Property(g => g.RefundedCoin).HasColumnName("refunded_coin");
            
            builder.Property(g => g.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(64).IsRequired();

            builder.Property(g => g.CreatedAt).HasColumnName("created_at");

            // 멱등성: 같은 유저가 같은 키로 두 번 구매 못 함
            builder.HasIndex(g => new { g.UserId, g.IdempotencyKey }).IsUnique();
            builder.HasOne<User>().WithMany().HasForeignKey(g => g.UserId);
            builder.HasOne<Song>().WithMany().HasForeignKey(g => g.SongId);

        }
    }
}
