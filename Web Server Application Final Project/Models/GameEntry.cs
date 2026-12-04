namespace Web_Server_Application_Final_Project.Models;

public class GameEntry
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public int GenreId { get; set; }

    public Genre Genre { get; set; } = null!;

    public string Platform { get; set; } = "Not specified";

    public string Status { get; set; } = "Played";

    public int? Rating { get; set; }

    public bool IsFeatured { get; set; }

    public string Review { get; set; } = string.Empty;
}
