namespace HotelRestAPI.Models;

public class SaunaReservation
{
    public int Id { get; set; }

    public int SaunaId { get; set; }

    public string FirstName { get; set; } = "";

    public string LastName { get; set; } = "";

    public string Email { get; set; } = "";

    public DateTime ReservationDate { get; set; }

    public bool IsPaid { get; set; }
}
