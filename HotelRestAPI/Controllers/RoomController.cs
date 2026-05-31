using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelRestAPI.Data;
using HotelRestAPI.Models;

namespace HotelRestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly RoomRepository repository = new();

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(repository.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var room = repository.GetById(id);

        if (room == null)
            return NotFound("Pokój nie istnieje");

        return Ok(room);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Add(Room room)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        repository.Add(room);

        return Ok(room);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var room = repository.GetById(id);

        if (room == null)
            return NotFound("Pokój nie istnieje");

        repository.Delete(id);

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public IActionResult Update(int id, Room room)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = repository.GetById(id);

        if (existing == null)
            return NotFound("Pokój nie istnieje");

        repository.Update(id, room);

        return Ok(room);
    }
}

