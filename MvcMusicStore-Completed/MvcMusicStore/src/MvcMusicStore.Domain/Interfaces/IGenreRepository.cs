using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Domain.Interfaces;

public interface IGenreRepository
{
    Task<IEnumerable<Genre>> GetAllAsync();
    Task<Genre?> GetByNameAsync(string name);
    Task<Genre?> GetByIdAsync(int id);
}
