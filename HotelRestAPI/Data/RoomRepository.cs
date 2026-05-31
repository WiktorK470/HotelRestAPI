using HotelRestAPI.Models;

namespace HotelRestAPI.Data;

public class RoomRepository
{
    private static List<Room> rooms = new()
    {
        new Room
        {
            Id = 1,
            Number = 101,
            Capacity = 2,
            Price = 200,
            IsAvailable = true
        },

        new Room
        {
            Id = 2,
            Number = 102,
            Capacity = 3,
            Price = 250,
            IsAvailable = true
        },

        new Room
        {
            Id = 3,
            Number = 201,
            Capacity = 4,
            Price = 320,
            IsAvailable = true
        }
    };

    public List<Room> GetAll()
    {
        return rooms;
    }

    public Room? GetById(int id)
    {
        return rooms.FirstOrDefault(r => r.Id == id);
    }

    public void Add(Room room)
    {
        room.Id =
            rooms.Max(r => r.Id) + 1;

        rooms.Add(room);
    }

    public void Update(int id, Room room)
    {
        var existing =
            GetById(id);

        if (existing != null)
        {
            existing.Number =
                room.Number;

            existing.Capacity =
                room.Capacity;

            existing.Price =
                room.Price;

            existing.IsAvailable =
                room.IsAvailable;
        }
    }

    public void Delete(int id)
    {
        var room =
            GetById(id);

        if (room != null)
        {
            rooms.Remove(room);
        }
    }
}