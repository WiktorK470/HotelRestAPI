using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelRestAPI.Data;
using HotelRestAPI.Models;

namespace HotelRestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SaunaController : ControllerBase
{
    private readonly SaunaRepository repository = new();

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(repository.GetAll());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Create(Sauna sauna)
    {
        repository.Add(sauna);

        return Ok(sauna);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var sauna = repository.GetById(id);

        if (sauna == null)
            return NotFound("Sauna nie istnieje");

        repository.Delete(id);

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public IActionResult Update(int id, Sauna sauna)
    {
        var existing =
            repository.GetById(id);

        if (existing == null)
            return NotFound(
                "Sauna nie istnieje"
            );

        repository.Update(
            id,
            sauna
        );

        return Ok(sauna);
    }

    [HttpPut("{id}/reserve")]
    public IActionResult Reserve(int id)
    {
        var sauna =
            repository.GetById(id);

        if (sauna == null)
        {
            return NotFound(
                "Sauna nie istnieje."
            );
        }

        if (!sauna.IsAvailable)
        {
            return BadRequest(
                "Sauna jest już zajęta."
            );
        }

        sauna.IsAvailable = false;

        return Ok(sauna);
    }
}
