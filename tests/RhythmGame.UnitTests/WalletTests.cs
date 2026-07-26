using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.UnitTests
{
    public class WalletTests
    {
        [Fact]
        public void CreditPlus()
        {
            // 코인 증가와 버전 체크
            var w = Wallet.Create(1);
            w.Credit(100);
            Assert.Equal(100, w.Balance);
            Assert.Equal(1, w.Version);
        }

        [Fact]
        public void DebitMinus()
        {
            // 잔액 감소
            var w = Wallet.Create(1);
            w.Credit(100);
            w.Debit(40);
            Assert.Equal(60, w.Balance);
            Assert.Equal(2, w.Version);
        }

        [Fact]
        public void DebitExcept()
        {
            // 잔액 부족 예외처리
            var w = Wallet.Create(1);
            w.Credit(10);
            Assert.Throws<InvalidOperationException>(() => w.Debit(100));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void CreditExcept(int a)
        {
            // 크레딧 0 이하 오류
            Assert.Throws<ArgumentException>(() => Wallet.Create(1).Credit(a));
        }
    }
}
