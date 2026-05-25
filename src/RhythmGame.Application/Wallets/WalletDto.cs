using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Wallets
{
    public record WalletDto(
        int Balance,
        int PityPoints,
        int PityRequired
        );
}