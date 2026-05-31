namespace HotelRestAPI.Models;

public class Reservation
{
    public int Id { get; set; }

    public int RoomId { get; set; }

    public string FirstName { get; set; } = "";

    public string LastName { get; set; } = "";

    public string Email { get; set; } = "";

    public DateTime DateFrom { get; set; }

    public DateTime DateTo { get; set; }

    public bool IsPaid { get; set; }
}