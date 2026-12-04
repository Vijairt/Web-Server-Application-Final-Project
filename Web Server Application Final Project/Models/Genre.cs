namespace Web_Server_Application_Final_Project.Models;

public class Genre
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<GameEntry> Games { get; set; } = new List<GameEntry>();
}
