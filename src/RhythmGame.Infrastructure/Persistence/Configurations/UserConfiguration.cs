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

            builder.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();

            builder.Property(u => u.CreatedAt).HasColumnName("created_at").IsRequired();

            builder.Property(u => u.LastLoginAt).HasColumnName("last_login_at");

        }
    }
}
