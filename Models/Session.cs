namespace SahneO.Models;

public class Session
{
    public int Id { get; set; }
    public int PlayId { get; set; }
    public int HallId { get; set; }
    public string PlayTitle { get; set; } = "";
    public string HallName { get; set; } = "";
    public DateTime StartsAt { get; set; }
    public decimal TicketPrice { get; set; }
    public override string ToString() => $"{StartsAt:dd.MM.yyyy HH:mm} | {HallName} | {TicketPrice:C0}";
}
