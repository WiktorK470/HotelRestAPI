using System.ComponentModel.DataAnnotations;

namespace HotelRestAPI.Models;

public class Room
{
    public int Id { get; set; }

    [Required]
    [Range(1, 9999)]
    public int Number { get; set; }

    [Range(1, 100)]
    public int Capacity { get; set; }

    [Range(1, 100000)]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; } = true;
}