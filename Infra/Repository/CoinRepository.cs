using Application.Interface.Repository;
using Domain.Enums;
using Infra.DTOs;
using Newtonsoft.Json;
using System.Text.Json;

namespace Infra.Repository
{
    public class CoinRepository : ICoinRepository
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public CoinRepository(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<decimal?> GetCotation(CoinType coinOrigin, CoinType coinDestiny)
        {
            var client = _httpClientFactory.CreateClient("MyApiClient");
            var result = await client.GetAsync($"/getcotation/{coinOrigin}-{coinDestiny}");

            if (result.IsSuccessStatusCode)
            {
                var content = await result.Content.ReadAsStringAsync();

                var resultJson = JsonConvert.DeserializeObject<ExchangeResponseDto>(content);
                if (resultJson != null)
                {
                    return resultJson.COTATION;

                }
            }
            return null;
        }
    }
}
