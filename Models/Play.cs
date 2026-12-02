namespace SahneO.Models;

public class Play
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Genre { get; set; } = "";
    public int DurationMinutes { get; set; }
    public string AgeLimit { get; set; } = "Genel";
    public string PosterImage { get; set; } = "";
    public override string ToString() => $"{Title}  •  {Genre}  •  {DurationMinutes} dk";
}
