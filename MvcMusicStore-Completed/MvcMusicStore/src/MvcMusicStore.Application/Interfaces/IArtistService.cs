using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Application.Interfaces;

public interface IArtistService
{
    Task<IEnumerable<Artist>> GetAllArtistsAsync();
    Task<Artist?> GetArtistByIdAsync(int id);
}
