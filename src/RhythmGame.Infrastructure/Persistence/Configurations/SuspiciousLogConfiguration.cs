using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    public class SuspiciousLogConfiguration : IEntityTypeConfiguration<SuspiciousLog>
    {
        public void Configure(EntityTypeBuilder<SuspiciousLog> builder)
        {
            builder.ToTable("suspicious_logs");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).HasColumnName("id").UseIdentityAlwaysColumn();

            builder.Property(s => s.UserId).HasColumnName("user_id");
            builder.Property(s => s.Reason).HasColumnName("reason").HasMaxLength(64).IsRequired();

            builder.Property(s => s.Detail).HasColumnName("detail").HasColumnType("jsonb");

            builder.Property(s => s.CreatedAt).HasColumnName("created_at");

            builder.HasOne<User>().WithMany().HasForeignKey(s => s.UserId);
        }
    }
}
