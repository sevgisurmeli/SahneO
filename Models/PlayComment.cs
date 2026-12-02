namespace SahneO.Models;

public class PlayComment
{
    public int Id { get; set; }
    public int PlayId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string CommentText { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}