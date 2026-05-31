using HotelRestAPI.Models;

namespace HotelRestAPI.Data;

public class SaunaRepository
{
    private static List<Sauna> saunas = new()
    {
        new Sauna { Id = 1, Name = "Finnish Sauna", Capacity = 6, IsAvailable = true, Price = 50 },
        new Sauna { Id = 2, Name = "Infrared Sauna", Capacity = 4, IsAvailable = true, Price = 40 },
        new Sauna { Id = 3, Name = "Steam Sauna", Capacity = 8, IsAvailable = true, Price = 60 }
    };

    public List<Sauna> GetAll()
    {
        return saunas;
    }

    public Sauna? GetById(int id)
    {
        return saunas.FirstOrDefault(s => s.Id == id);
    }

    public void Add(Sauna sauna)
    {
        sauna.Id = saunas.Max(s => s.Id) + 1;
        saunas.Add(sauna);
    }

    public void Delete(int id)
    {
        var sauna = GetById(id);
        if (sauna != null)
            saunas.Remove(sauna);
    }

    public void Update(int id, Sauna sauna)
    {
        var existing = saunas.FirstOrDefault(s => s.Id == id);

        if (existing != null)
        {
            existing.Name = sauna.Name;
            existing.Capacity = sauna.Capacity;
            existing.Price = sauna.Price;     
            existing.IsAvailable = sauna.IsAvailable;
        }
    }
}