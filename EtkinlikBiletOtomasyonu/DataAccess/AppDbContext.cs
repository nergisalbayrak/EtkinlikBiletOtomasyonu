using Microsoft.EntityFrameworkCore;
using EtkinlikBiletOtomasyonu.Entities;

namespace EtkinlikBiletOtomasyonu.DataAccess;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=127.0.0.1;Port=5433;Database=etkinlik_bilet_db;Username=postgres;Password=postgres");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<User>().Property(u => u.Id).HasColumnName("id");
        modelBuilder.Entity<User>().Property(u => u.Username).HasColumnName("username");
        modelBuilder.Entity<User>().Property(u => u.Email).HasColumnName("email");
        modelBuilder.Entity<User>().Property(u => u.PasswordHash).HasColumnName("password_hash");
        modelBuilder.Entity<User>().Property(u => u.Role).HasColumnName("role");
        modelBuilder.Entity<User>().Property(u => u.CreatedAt).HasColumnName("created_at");

        modelBuilder.Entity<Category>().ToTable("categories");
        modelBuilder.Entity<Category>().HasKey(c => c.Id);
        modelBuilder.Entity<Category>().Property(c => c.Id).HasColumnName("id");
        modelBuilder.Entity<Category>().Property(c => c.Name).HasColumnName("name");
        modelBuilder.Entity<Category>().Property(c => c.Description).HasColumnName("description");

        modelBuilder.Entity<Venue>().ToTable("venues");
        modelBuilder.Entity<Venue>().HasKey(v => v.Id);
        modelBuilder.Entity<Venue>().Property(v => v.Id).HasColumnName("id");
        modelBuilder.Entity<Venue>().Property(v => v.Name).HasColumnName("name");
        modelBuilder.Entity<Venue>().Property(v => v.Address).HasColumnName("address");
        modelBuilder.Entity<Venue>().Property(v => v.Capacity).HasColumnName("capacity");
        modelBuilder.Entity<Venue>().Property(v => v.RowCount).HasColumnName("row_count");
        modelBuilder.Entity<Venue>().Property(v => v.ColumnCount).HasColumnName("column_count");

        modelBuilder.Entity<Event>().ToTable("events");
        modelBuilder.Entity<Event>().HasKey(e => e.Id);
        modelBuilder.Entity<Event>().Property(e => e.Id).HasColumnName("id");
        modelBuilder.Entity<Event>().Property(e => e.Title).HasColumnName("title");
        modelBuilder.Entity<Event>().Property(e => e.Description).HasColumnName("description");
        modelBuilder.Entity<Event>().Property(e => e.EventDate).HasColumnName("event_date");
        modelBuilder.Entity<Event>().Property(e => e.CategoryId).HasColumnName("category_id");
        modelBuilder.Entity<Event>().Property(e => e.VenueId).HasColumnName("venue_id");
        modelBuilder.Entity<Event>().Property(e => e.Price).HasColumnName("price");
        modelBuilder.Entity<Event>().Property(e => e.AvailableSeats).HasColumnName("available_seats");

        modelBuilder.Entity<Ticket>().ToTable("tickets");
        modelBuilder.Entity<Ticket>().HasKey(t => t.Id);
        modelBuilder.Entity<Ticket>().Property(t => t.Id).HasColumnName("id");
        modelBuilder.Entity<Ticket>().Property(t => t.EventId).HasColumnName("event_id");
        modelBuilder.Entity<Ticket>().Property(t => t.UserId).HasColumnName("user_id");
        modelBuilder.Entity<Ticket>().Property(t => t.SeatNumber).HasColumnName("seat_number");
        modelBuilder.Entity<Ticket>().Property(t => t.PurchaseDate).HasColumnName("purchase_date");
        modelBuilder.Entity<Ticket>().Property(t => t.Status).HasColumnName("status");
    }
}
