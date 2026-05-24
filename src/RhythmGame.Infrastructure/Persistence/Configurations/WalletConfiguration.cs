using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            builder.ToTable("wallets", t => t.HasCheckConstraint("ck_wallet_balance_nonneg", "balance >= 0"));

            builder.HasKey(w => w.UserId);

            builder.Property(w => w.UserId).HasColumnName("user_id").ValueGeneratedNever();

            builder.Property(w => w.Balance).HasColumnName("balance").HasDefaultValue(0);

            // 동시성 제어, 락 (자동으로 updated_at 컬럼 업데이트, 동시 갱신시 예외처리 발생)
            builder.Property(w => w.Version).HasColumnName("version").IsConcurrencyToken(); 

            builder.Property(w => w.UpdatedAt).HasColumnName("updated_at");

            // user 테이블과 1:1 join 관계 ( wallet pk = user fk)
            builder.HasOne<User>().WithOne().HasForeignKey<Wallet>(w => w.UserId);
        }
    }
}
