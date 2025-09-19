using Application.Application;
using Application.Interface.Repository;
using Domain.Enums;
using Moq;

namespace Test.Application
{
    public class CoinApplicationTest
    {
        [Fact]
        public void CalculateFee_ShouldReturnTenPercentOfAmount()
        {
            var mockRepo = new Mock<ICoinRepository>();
            var app = new CoinApplication(mockRepo.Object);

            var fee = app.CalculateFee(100);

            Assert.Equal(10, fee);
        }

        [Fact]
        public async Task ConvertCoin_ShouldReturnTransactionCurrency_WhenValidCotation()
        {
            var mockRepo = new Mock<ICoinRepository>();
            mockRepo.Setup(r => r.GetCotation(CoinType.BRL, CoinType.USD)).ReturnsAsync(0.25M);
            mockRepo.Setup(r => r.GetCotation(CoinType.BRL, CoinType.EUR)).ReturnsAsync(0.20M);

            var app = new CoinApplication(mockRepo.Object);

            var transaction = await app.ConvertCoin(CoinType.BRL, CoinType.EUR, 200);

            Assert.Equal(200, transaction.Amount);
            Assert.Equal(CoinType.BRL, transaction.TypeOrigin);
            Assert.Equal(CoinType.EUR, transaction.TypeDestiny);
            Assert.True(transaction.AmountOut > 0);
        }

        [Fact]
        public async Task ConvertCoin_ShouldThrowException_WhenCotationIsNull()
        {
            var mockRepo = new Mock<ICoinRepository>();
            mockRepo.Setup(r => r.GetCotation(CoinType.BRL, CoinType.USD)).ReturnsAsync((decimal?)null);
            mockRepo.Setup(r => r.GetCotation(CoinType.BRL, CoinType.EUR)).ReturnsAsync(0.20M);

            var app = new CoinApplication(mockRepo.Object);

            await Assert.ThrowsAsync<ArgumentException>(async () =>
                await app.ConvertCoin(CoinType.BRL, CoinType.EUR, 200));
        }
    }
}

