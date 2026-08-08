using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence
{
    // DB 커넥션 설정
    public class RhythmGameDbContext : DbContext
    {
        public RhythmGameDbContext(DbContextOptions<RhythmGameDbContext> options ): base(options){ }

        public DbSet<User> Users => Set<User>();

        public DbSet<Song> Songs => Set<Song>();
        public DbSet<SongChart> SongCharts => Set<SongChart>();
        public DbSet<Wallet> Wallets => Set<Wallet>();
        public DbSet<Inventory> Inventory => Set<Inventory>();
        public DbSet<GachaPull> GachaPulls => Set<GachaPull>();
        public DbSet<PityCounter> PityCounters => Set<PityCounter>();

        public DbSet<CoinGrant> CoinGrants => Set<CoinGrant>();
        public DbSet<PlaySession> PlaySessions => Set<PlaySession>();
        public DbSet<Score> Scores => Set<Score>();
        public DbSet<SuspiciousLog> SuspiciousLogs => Set<SuspiciousLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 같은 어셈블리(RhythmGame.Infrastructure)의 IEntityTypeConfiguration들을 자동 적용
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RhythmGameDbContext).Assembly);
        }
    }
}
