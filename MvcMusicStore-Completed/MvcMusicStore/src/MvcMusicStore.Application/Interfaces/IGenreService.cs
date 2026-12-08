using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Application.Interfaces;

public interface IGenreService
{
    Task<IEnumerable<Genre>> GetAllGenresAsync();
    Task<Genre?> GetGenreByNameAsync(string name);
    Task<Genre?> GetGenreByIdAsync(int id);
}
