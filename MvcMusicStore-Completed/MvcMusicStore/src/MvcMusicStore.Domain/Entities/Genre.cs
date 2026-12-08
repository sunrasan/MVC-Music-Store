namespace MvcMusicStore.Domain.Entities;

public class Genre
{
    public int GenreId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Album> Albums { get; set; } = new();
}
