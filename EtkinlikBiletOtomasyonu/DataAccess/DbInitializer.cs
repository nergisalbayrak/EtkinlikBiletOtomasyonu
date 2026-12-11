using Microsoft.EntityFrameworkCore;
using EtkinlikBiletOtomasyonu.Entities;

namespace EtkinlikBiletOtomasyonu.DataAccess;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Users.Any())
        {
            var admin = new User
            {
                Username = "Admin User",
                Email = "admin@etkinlik.com",
                PasswordHash = "123456",
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            };

            var customer = new User
            {
                Username = "Test Müşteri",
                Email = "musteri@etkinlik.com",
                PasswordHash = "123456",
                Role = "Customer",
                CreatedAt = DateTime.UtcNow
            };

            context.Users.AddRange(admin, customer);
        }

        if (!context.Categories.Any())
        {
            var categories = new[]
            {
                new Category { Name = "Konser", Description = "Canlı müzik ve konser etkinlikleri" },
                new Category { Name = "Tiyatro", Description = "Sahne sanatları ve tiyatro gösterimleri" },
                new Category { Name = "Sinema", Description = "Film gösterimleri ve gala etkinlikleri" }
            };
            context.Categories.AddRange(categories);
        }

        if (!context.Venues.Any())
        {
            var venues = new[]
            {
                new Venue { Name = "Ana Sahne", Address = "Merkez Mah. Kültür Cad. No:1", Capacity = 80, RowCount = 8, ColumnCount = 10 },
                new Venue { Name = "Küçük Salon", Address = "Sanat Sok. No:5", Capacity = 40, RowCount = 5, ColumnCount = 8 }
            };
            context.Venues.AddRange(venues);
            context.SaveChanges();
        }

        if (!context.Events.Any())
        {
            var konserCat = context.Categories.FirstOrDefault(c => c.Name == "Konser") ?? context.Categories.First();
            var tiyatroCat = context.Categories.FirstOrDefault(c => c.Name == "Tiyatro") ?? context.Categories.First();
            var sinemaCat = context.Categories.FirstOrDefault(c => c.Name == "Sinema") ?? context.Categories.First();
            var anaSahne = context.Venues.FirstOrDefault(v => v.Name == "Ana Sahne") ?? context.Venues.First();
            var kucukSalon = context.Venues.FirstOrDefault(v => v.Name == "Küçük Salon") ?? context.Venues.First();

            var events = new[]
            {
                new Event { Title = "Tarkan Konseri", Description = "Megastar Tarkan unutulmaz şarkılarıyla dev konserde!", EventDate = DateTime.UtcNow.AddDays(5), CategoryId = konserCat.Id, VenueId = anaSahne.Id, Price = 750.00m, AvailableSeats = anaSahne.Capacity },
                new Event { Title = "Hamlet Tiyatrosu", Description = "Klasik Shakespeare oyunu modern yorumuyla sahneleniyor.", EventDate = DateTime.UtcNow.AddDays(10), CategoryId = tiyatroCat.Id, VenueId = kucukSalon.Id, Price = 300.00m, AvailableSeats = kucukSalon.Capacity },
                new Event { Title = "Interstellar IMAX", Description = "Bilimkurgu şaheseri dev ekran ve mükemmel ses kalitesiyle.", EventDate = DateTime.UtcNow.AddDays(3), CategoryId = sinemaCat.Id, VenueId = anaSahne.Id, Price = 150.00m, AvailableSeats = anaSahne.Capacity },
                new Event { Title = "Sertab Erener Konseri", Description = "Güçlü sesi ve dillerden düşmeyen hitleriyle müzik ziyafeti.", EventDate = DateTime.UtcNow.AddDays(15), CategoryId = konserCat.Id, VenueId = anaSahne.Id, Price = 500.00m, AvailableSeats = anaSahne.Capacity }
            };
            context.Events.AddRange(events);
        }

        context.SaveChanges();
    }
}
