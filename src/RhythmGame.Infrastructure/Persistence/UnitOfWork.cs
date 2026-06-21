using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using RhythmGame.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Infrastructure.Persistence
{
    // EF Core 기반 Unit of Work 구현.
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RhythmGameDbContext _db;
        public UnitOfWork(RhythmGameDbContext db)
        {
            _db = db;
        }

        public async Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default)
        {
            var transaction = await _db.Database.BeginTransactionAsync(ct);
            return new EfTransaction(transaction);
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // 동시 가챠 등으로 version 토큰이 어긋나면 여기로. Application이 아는 예외로 변환.
                throw new ConcurrencyConflictException("동시 이벤트 발생 ", ex);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg
                                   && pg.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                // 같은 멱등성 키로 동시 삽입 → 중복. Application이 아는 예외로 변환.
                throw new IdempotencyConflictException("중복 요청(멱등성 키 충돌)", ex);
            }
        }
    }

    //
    // EF Core IDbContextTransaction을 ITransaction으로 감싼 어댑터.
    //
    public class EfTransaction : ITransaction
    {
        private readonly IDbContextTransaction _transaction;

        public EfTransaction(IDbContextTransaction transaction)
        {
            _transaction = transaction;
        }

        public Task CommitAsync(CancellationToken ct = default)
        {
            return _transaction.CommitAsync(ct);
        }

        public Task RollbackAsync(CancellationToken ct = default)
        {
            return _transaction.RollbackAsync(ct);
        }

        // transaction 자동 정리
        public ValueTask DisposeAsync()
        {
            return _transaction.DisposeAsync();
        }

    }
    
}
