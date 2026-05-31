using HotelRestAPI.Models;

namespace HotelRestAPI.Data;

public class ReservationRepository
{
    private static List<Reservation> reservations = new();

    public List<Reservation> GetAll()
    {
        return reservations;
    }

    public void Add(Reservation reservation)
    {
        reservation.Id =
            reservations.Count == 0
            ? 1
            : reservations.Max(r => r.Id) + 1;

        reservations.Add(reservation);

        var roomRepository =
            new RoomRepository();

        var room =
            roomRepository.GetById(
                reservation.RoomId);

        if (room != null)
        {
            room.IsAvailable = false;
        }
    }
}