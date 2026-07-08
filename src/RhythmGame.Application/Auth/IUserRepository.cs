using RhythmGame.Domain.Entities;
using System;

namespace RhythmGame.Application.Auth
{
    public interface IUserRepository
    {
        Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default);  // 유저 이름 존재 확인
        Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);    // 유저 이름으로 가져오기
        Task<User?> GetByIdAsync(long id, CancellationToken ct = default);  // 유저 id 로 가져오기

        void Add(User user);    // 유저 추가
        void AddWallet(Wallet wallet);  // 지갑 추가
        void AddPityCounter(PityCounter pityCounter);   // 천장 추가

        Task<User?> GetByGoogleSubAsync(string googleSub, CancellationToken ct = default);  // 구글 sub 조회

        Task<Dictionary<long, string>> GetUsernamesByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken ct = default);   // 유저 이름, id 전체 가져오기

        Task<Dictionary<long, string?>> GetDisplayNamesByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken ct = default);   // 공개 닉넴 가져오기
        // Task AddAsync(User user, CancellationToken ct = default);

        // 저장은 unit of work에서 담당, transaction 처리때문
        // Task SaveChangesAsync(CancellationToken ct=default);    // 큐에 쌓인 변경사항 저장
    }
}
