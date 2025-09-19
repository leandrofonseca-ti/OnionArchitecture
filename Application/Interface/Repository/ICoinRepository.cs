using Domain.Enums;

namespace Application.Interface.Repository
{
    public interface ICoinRepository
    {
        Task<decimal?> GetCotation(CoinType coinOrigin,CoinType coinDestiny);
    }
}
