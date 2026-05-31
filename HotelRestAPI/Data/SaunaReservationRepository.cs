using HotelRestAPI.Models;

namespace HotelRestAPI.Data;

public class SaunaReservationRepository
{
    private static List<SaunaReservation>
        reservations = new();

    public List<SaunaReservation> GetAll()
    {
        return reservations;
    }

    public void Add(
        SaunaReservation reservation)
    {
        reservation.Id =
            reservations.Count == 0
            ? 1
            : reservations.Max(
                r => r.Id
            ) + 1;

        reservations.Add(
            reservation
        );
    }
}
