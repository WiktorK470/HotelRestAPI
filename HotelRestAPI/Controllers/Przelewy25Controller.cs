using Microsoft.AspNetCore.Mvc;
using HotelRestAPI.Models;

namespace HotelRestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class Przelewy25Controller : ControllerBase
{

    [HttpPost]
    public IActionResult Pay(Przelewy25Payment payment)
    {
        return Ok(new
        {
            message = "Payment accepted",
            provider = "Przelewy25",
            orderId = payment.OrderId,
            amount = payment.Amount,
            currency = payment.Currency,
            status = "SUCCESS"
        });
    }

}