namespace EtkinlikBiletOtomasyonu.Entities;

public class Venue
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int RowCount { get; set; } = 5;
    public int ColumnCount { get; set; } = 8;
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
