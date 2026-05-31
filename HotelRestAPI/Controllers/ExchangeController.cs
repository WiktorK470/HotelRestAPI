using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;

namespace HotelRestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExchangeController : ControllerBase
{
    [HttpGet("usd")]
    public async Task<IActionResult> GetUsdRate()
    {
        var client = new HttpClient();

        var response = await client.GetAsync("https://api.nbp.pl/api/exchangerates/rates/A/USD");

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode(500, "Błąd pobierania danych z API NBP");
        }

        var content = await response.Content.ReadAsStringAsync();

        return Ok(JsonDocument.Parse(content));
    }
}