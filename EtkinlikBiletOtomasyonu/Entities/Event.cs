namespace EtkinlikBiletOtomasyonu.Entities;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public int VenueId { get; set; }
    public Venue? Venue { get; set; }
    public decimal Price { get; set; }
    public int AvailableSeats { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
