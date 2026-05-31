namespace HotelRestAPI.Models;

public class Sauna
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int Capacity { get; set; }

    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }
}