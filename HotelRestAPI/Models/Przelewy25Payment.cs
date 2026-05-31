namespace HotelRestAPI.Models;

public class Przelewy25Payment
{
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public string Email { get; set; }
}