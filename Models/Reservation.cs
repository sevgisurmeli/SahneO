namespace SahneO.Models;

public class Reservation
{
    public int Id { get; set; }
    public string PlayTitle { get; set; } = "";
    public string HallName { get; set; } = "";
    public DateTime StartsAt { get; set; }
    public string SeatCode { get; set; } = "";
    public decimal Price { get; set; }
    public string Status { get; set; } = "Aktif";
}
