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

            var ahmet = new User
            {
                Username = "Ahmet Yılmaz",
                Email = "ahmet@ornek.com",
                PasswordHash = "123456",
                Role = "Customer",
                CreatedAt = DateTime.UtcNow
            };

            var zeynep = new User
            {
                Username = "Zeynep Kaya",
                Email = "zeynep@ornek.com",
                PasswordHash = "123456",
                Role = "Customer",
                CreatedAt = DateTime.UtcNow
            };

            var can = new User
            {
                Username = "Can Demir",
                Email = "can@ornek.com",
                PasswordHash = "123456",
                Role = "Customer",
                CreatedAt = DateTime.UtcNow
            };

            context.Users.AddRange(admin, customer, ahmet, zeynep, can);
            context.SaveChanges();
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
                new Event { Title = "Tarkan Konseri", Description = "Megastar Tarkan unutulmaz şarkılarıyla dev konserde!", EventDate = DateTime.UtcNow.AddDays(5), CategoryId = konserCat.Id, VenueId = anaSahne.Id, Price = 750.00m, AvailableSeats = anaSahne.Capacity - 10 },
                new Event { Title = "Hamlet Tiyatrosu", Description = "Klasik Shakespeare oyunu modern yorumuyla sahneleniyor.", EventDate = DateTime.UtcNow.AddDays(10), CategoryId = tiyatroCat.Id, VenueId = kucukSalon.Id, Price = 300.00m, AvailableSeats = kucukSalon.Capacity - 5 },
                new Event { Title = "Interstellar IMAX", Description = "Bilimkurgu şaheseri dev ekran ve mükemmel ses kalitesiyle.", EventDate = DateTime.UtcNow.AddDays(3), CategoryId = sinemaCat.Id, VenueId = anaSahne.Id, Price = 150.00m, AvailableSeats = anaSahne.Capacity - 8 },
                new Event { Title = "Sertab Erener Konseri", Description = "Güçlü sesi ve dillerden düşmeyen hitleriyle müzik ziyafeti.", EventDate = DateTime.UtcNow.AddDays(15), CategoryId = konserCat.Id, VenueId = anaSahne.Id, Price = 500.00m, AvailableSeats = anaSahne.Capacity - 12 },
                new Event { Title = "Cem Yılmaz Stand-Up", Description = "Gülmek garanti! En yeni gösterisiyle karşınızda.", EventDate = DateTime.UtcNow.AddDays(8), CategoryId = tiyatroCat.Id, VenueId = anaSahne.Id, Price = 600.00m, AvailableSeats = anaSahne.Capacity - 15 },
                new Event { Title = "Zeynep Bastık Konseri", Description = "Akustik ve pop şarkılarıyla açıkhava konseri.", EventDate = DateTime.UtcNow.AddDays(12), CategoryId = konserCat.Id, VenueId = kucukSalon.Id, Price = 400.00m, AvailableSeats = kucukSalon.Capacity - 6 },
                new Event { Title = "Oppenheimer Film Gösterimi", Description = "Christopher Nolan'ın başyapıtı sinemaseverlerle buluşuyor.", EventDate = DateTime.UtcNow.AddDays(4), CategoryId = sinemaCat.Id, VenueId = kucukSalon.Id, Price = 120.00m, AvailableSeats = kucukSalon.Capacity - 4 }
            };
            context.Events.AddRange(events);
            context.SaveChanges();

            // Örnek Bilet / Koltuk kayıtları ekleyelim (Satıldı ve Rezerve)
            var testCustomer = context.Users.FirstOrDefault(u => u.Email == "musteri@etkinlik.com")
                ?? context.Users.FirstOrDefault(u => u.Role == "Customer")
                ?? context.Users.First();

            var otherCustomers = context.Users
                .Where(u => u.Email == "ahmet@ornek.com" || u.Email == "zeynep@ornek.com" || u.Email == "can@ornek.com")
                .ToArray();

            if (otherCustomers.Length == 0)
            {
                otherCustomers = new[] { testCustomer };
            }

            var allEvents = context.Events.ToList();
            var ticketsList = new List<Ticket>();

            for (int evIndex = 0; evIndex < allEvents.Count; evIndex++)
            {
                var ev = allEvents[evIndex];

                // Her etkinlik için 3 Rezerve, 5 Satıldı oluşturalım
                // musteri@etkinlik.com kullanıcısına yalnızca 1 Satıldı ve 1 Rezerve atanır, diğerleri ahmet/zeynep/can arasında dağıtılır
                for (int i = 1; i <= 3; i++)
                {
                    int ownerId = (evIndex == 1 && i == 1)
                        ? testCustomer.Id
                        : otherCustomers[(evIndex + i) % otherCustomers.Length].Id;

                    ticketsList.Add(new Ticket
                    {
                        EventId = ev.Id,
                        UserId = ownerId,
                        SeatNumber = $"K-{i}",
                        PurchaseDate = DateTime.UtcNow.AddDays(-2),
                        Status = "Rezerve"
                    });
                }
                for (int i = 4; i <= 8; i++)
                {
                    int ownerId = (evIndex == 0 && i == 4)
                        ? testCustomer.Id
                        : otherCustomers[(evIndex + i) % otherCustomers.Length].Id;

                    ticketsList.Add(new Ticket
                    {
                        EventId = ev.Id,
                        UserId = ownerId,
                        SeatNumber = $"K-{i}",
                        PurchaseDate = DateTime.UtcNow.AddDays(-1),
                        Status = "Satıldı"
                    });
                }
            }
            context.Tickets.AddRange(ticketsList);
        }

        context.SaveChanges();
    }
}
