using API.DTOs;
using Application.Interface.Application;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExchangeController : Controller
    {
        private readonly IExchangeApplication _exchangeApplication;
        public ExchangeController(IExchangeApplication exchangeApplication)
        {
            _exchangeApplication = exchangeApplication;
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ExchangeDto exchange)
        {
            var result = await _exchangeApplication.ConvertCoin(exchange.CoinOrigin, exchange.CoinDestiny, exchange.Amount);
            return Ok(result);

        }
    }
}
