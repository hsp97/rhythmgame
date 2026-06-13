using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class CoinGrantConfiguration : IEntityTypeConfiguration<CoinGrant>
    {
        public void Configure(EntityTypeBuilder<CoinGrant> builder)
        {
            builder.ToTable("coin_grants");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).HasColumnName("id").UseIdentityAlwaysColumn();

            builder.Property(c => c.UserId).HasColumnName("user_id");
            builder.Property(c => c.Amount).HasColumnName("amount");

            builder.Property(c => c.Reason).HasColumnName("reason").HasConversion<string>().HasMaxLength(32);

            builder.Property(c => c.ReferenceId).HasColumnName("reference_id");
            builder.Property(c => c.CreatedAt).HasColumnName("created_at");

            builder.HasIndex(c => c.UserId).HasDatabaseName("idx_coin_grant_user");
            builder.HasOne<User>().WithMany().HasForeignKey(c => c.UserId);
        }
    }
    
}
