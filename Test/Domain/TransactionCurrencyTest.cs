using Domain.Entity;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Domain
{
    public class TransactionCurrencyTest
    {

        [Fact]
        public void Constructor_ShouldCreateTransactionCurrency_WhenValidParameters()
        {
            var transaction = new TransactionCurrency(100, CoinType.BRL, CoinType.USD);

            Assert.Equal(100, transaction.Amount);
            Assert.Equal(CoinType.BRL, transaction.TypeOrigin);
            Assert.Equal(CoinType.USD, transaction.TypeDestiny);
            Assert.NotEqual(Guid.Empty, transaction.Id);
        }

        [Fact]
        public void Constructor_ShouldThrowException_WhenOriginEqualsDestiny()
        {
            Assert.Throws<ArgumentException>(() =>
                new TransactionCurrency(100, CoinType.BRL, CoinType.BRL));
        }

        [Fact]
        public void Constructor_ShouldThrowException_WhenAmountIsZeroOrNegative()
        {
            Assert.Throws<ArgumentException>(() =>
                new TransactionCurrency(0, CoinType.BRL, CoinType.USD));

            Assert.Throws<ArgumentException>(() =>
                new TransactionCurrency(-10, CoinType.BRL, CoinType.USD));
        }

        [Fact]
        public void ToConvert_ShouldSetAmountOut_WhenValidConversion()
        {
            var transaction = new TransactionCurrency(200, CoinType.BRL, CoinType.USD);
            transaction.ToConvert(0.25M, 0.20M);

            var expectedFee = TransactionCurrency.CalculateFee(200);
            var expectedAmountWithoutFee = 200 - expectedFee;
            var expectedAmountOut = expectedAmountWithoutFee * 0.20M;

            Assert.Equal(expectedAmountOut, transaction.AmountOut);
        }

        [Fact]
        public void ToConvert_ShouldThrowException_WhenTotalInDollarIsLessThanTen()
        {
            var transaction = new TransactionCurrency(20, CoinType.BRL, CoinType.USD);
            Assert.Throws<ArgumentException>(() =>
                transaction.ToConvert(0.4M, 0.2M)); // (20 - 2) * 0.4 = 7.2 < 10
        }

        [Fact]
        public void CalculateFee_ShouldReturnTenPercentOfAmount()
        {
            var fee = TransactionCurrency.CalculateFee(100);
            Assert.Equal(10, fee);
        }
    }
}
