using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class PityCounterConfiguration : IEntityTypeConfiguration<PityCounter>
    {
        public void Configure(EntityTypeBuilder<PityCounter> builder)
        {
            builder.ToTable("pity_counters", t =>t.HasCheckConstraint("ck_pity_points_nonneg", "points >= 0"));

            builder.HasKey(p => p.UserId);
            builder.Property(p => p.UserId).HasColumnName("user_id");

            builder.Property(p => p.Points).HasColumnName("points").HasDefaultValue(0);
            builder.Property(p => p.Version).HasColumnName("version").IsConcurrencyToken();
            builder.Property(p => p.UpdatedAt).HasColumnName("updated_at");

            builder.HasOne<User>().WithOne().HasForeignKey<PityCounter>(p => p.UserId);
        }
    }
}
