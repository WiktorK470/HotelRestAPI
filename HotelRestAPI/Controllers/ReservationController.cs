using Microsoft.AspNetCore.Mvc;
using HotelRestAPI.Data;
using HotelRestAPI.Models;

namespace HotelRestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationController : ControllerBase
{
    private readonly ReservationRepository repository = new();
    private readonly RoomRepository roomRepository = new();

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(repository.GetAll());
    }

    [HttpPost]
    public IActionResult Add(
        Reservation reservation)
    {
        var room =
            roomRepository.GetById(
                reservation.RoomId
            );

        if (room == null)
        {
            return NotFound(
                "Pokój nie istnieje."
            );
        }

        if (!room.IsAvailable)
        {
            return BadRequest(
                "Pokój jest już zajęty."
            );
        }

        repository.Add(
            reservation
        );

        return Ok(
            reservation
        );
    }
}

