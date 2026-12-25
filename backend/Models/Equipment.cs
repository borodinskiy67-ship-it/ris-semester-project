namespace backend.Models;

public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? InventoryNumber { get; set; }
    public string? Location { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
