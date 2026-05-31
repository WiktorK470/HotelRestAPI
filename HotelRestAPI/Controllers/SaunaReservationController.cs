using Microsoft.AspNetCore.Mvc;
using HotelRestAPI.Data;
using HotelRestAPI.Models;

namespace HotelRestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SaunaReservationController
    : ControllerBase
{
    private readonly
        SaunaReservationRepository
        repository = new();

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(
            repository.GetAll()
        );
    }

    [HttpPost]
    public IActionResult Add(
        SaunaReservation reservation)
    {
        repository.Add(
            reservation
        );

        return Ok(
            reservation
        );
    }
}
