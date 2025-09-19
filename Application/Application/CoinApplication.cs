using Application.Interface.Application;
using Application.Interface.Repository;
using Domain.Entity;
using Domain.Enums;

namespace Application.Application
{
    public class CoinApplication : IExchangeApplication
    {
        private readonly ICoinRepository _coinRepository;

        public CoinApplication(ICoinRepository coinRepository)
        {
            _coinRepository = coinRepository;
        }

        public decimal CalculateFee(decimal amount)
        {
            var amountFee = TransactionCurrency.CalculateFee(amount);
            return amountFee;
        }

        public async Task<TransactionCurrency> ConvertCoin(CoinType coinOrigin, CoinType coinDestiny, decimal amount)
        {
            var transaction = new TransactionCurrency(amount, coinOrigin, coinDestiny);

            var cotationDolar = await _coinRepository.GetCotation(coinOrigin, CoinType.USD);
            var cotationDestiny = await _coinRepository.GetCotation(coinOrigin, coinDestiny);

            if (cotationDolar is null || cotationDestiny is null)
                throw new ArgumentException("Cotation not found!");

            transaction.ToConvert(cotationDolar.Value, cotationDestiny.Value);

            return transaction;
        }
    }
}
