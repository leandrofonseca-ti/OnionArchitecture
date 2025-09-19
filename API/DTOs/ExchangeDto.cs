using Domain.Enums;

namespace API.DTOs
{
    public class ExchangeDto
    {
        public CoinType CoinOrigin { get; set; }
        public CoinType CoinDestiny { get; set; }
        public decimal Amount { get; set; }
    }



}
