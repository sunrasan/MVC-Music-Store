using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Domain.Interfaces;

public interface IArtistRepository
{
    Task<IEnumerable<Artist>> GetAllAsync();
    Task<Artist?> GetByIdAsync(int id);
}
