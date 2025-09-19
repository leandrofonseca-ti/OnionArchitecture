using Domain.Entity;
using Domain.Enums;

namespace Application.Interface.Application
{
    public interface IExchangeApplication
    {
        Task<TransactionCurrency> ConvertCoin(CoinType coinOrigin, CoinType coinDestiny, decimal amount);
        decimal CalculateFee(decimal amount);
 
    }
}
