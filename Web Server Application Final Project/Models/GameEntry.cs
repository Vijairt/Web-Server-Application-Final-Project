namespace Web_Server_Application_Final_Project.Models;

public class GameEntry
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public int GenreId { get; set; }

    public Genre Genre { get; set; } = null!;

    public string Description { get; set; } = string.Empty;
}
