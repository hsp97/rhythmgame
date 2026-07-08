using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence.Configurations
{
    // typeorm 
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id).HasColumnName("id").UseIdentityAlwaysColumn();

            builder.Property(u => u.Username).HasColumnName("username").HasMaxLength(32).IsRequired();

            builder.HasIndex(u => u.Username).IsUnique();

            builder.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(255);

            builder.Property(u => u.Provider).HasColumnName("provider").HasConversion<int>().IsRequired();

            builder.Property(u => u.GoogleSub).HasColumnName("google_sub").HasMaxLength(255);

            builder.Property(u => u.DisplayName).HasColumnName("display_name").HasMaxLength(64);

            // 파티션 인덱스(구글 SUB 있을때만 유니크)
            builder.HasIndex(u => u.GoogleSub).IsUnique().HasFilter("google_sub IS NOT NULL");

            builder.Property(u => u.Email).HasColumnName("email").HasMaxLength(320);

            builder.Property(u => u.CreatedAt).HasColumnName("created_at").IsRequired();

            builder.Property(u => u.LastLoginAt).HasColumnName("last_login_at");

        }
    }
}
