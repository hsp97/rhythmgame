using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Application.Common
{
    public interface IUnitOfWork
    {
        // 변경사항을 DB에 저장한다
        Task<int> SaveChangesAsync(CancellationToken ct = default);

        // 트랜잭션을 시작한다
        Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default);
    }

    // IAsyncDisposable = 진행 중인 트랜잭션. using으로 자동 정리된다
    public interface ITransaction : IAsyncDisposable
    {
        Task CommitAsync(CancellationToken ct = default);
        Task RollbackAsync(CancellationToken ct = default);
    }
}
