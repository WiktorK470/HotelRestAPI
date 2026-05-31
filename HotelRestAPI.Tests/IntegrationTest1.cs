using HotelRestAPI.Data;
using HotelRestAPI.Models;
using Xunit;

namespace HotelRestAPI.Tests;

public class IntegrationTest1
{
    [Fact]
    public void GetAllRooms_ReturnsRooms()
    {
        var repository = new RoomRepository();

        var rooms = repository.GetAll();

        Assert.NotNull(rooms);
        Assert.NotEmpty(rooms);
    }

    [Fact]
    public void GetRoomById_ReturnsCorrectRoom()
    {
        var repository = new RoomRepository();

        var room = repository.GetById(1);

        Assert.NotNull(room);
        Assert.Equal(1, room.Id);
    }

    [Fact]
    public void AddRoom_AddsNewRoom()
    {
        var repository = new RoomRepository();

        int before =
            repository.GetAll().Count;

        repository.Add(
            new Room
            {
                Number = 999,
                Capacity = 2,
                Price = 123,
                IsAvailable = true
            });

        int after =
            repository.GetAll().Count;

        Assert.Equal(
            before + 1,
            after);
    }
}

