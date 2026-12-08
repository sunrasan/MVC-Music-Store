using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Application.Interfaces;

public interface IAlbumService
{
    Task<IEnumerable<Album>> GetAllAlbumsAsync();
    Task<IEnumerable<Album>> GetTopSellingAlbumsAsync(int count);
    Task<Album?> GetAlbumByIdAsync(int id);
    Task<Album> CreateAlbumAsync(Album album);
    Task<Album> UpdateAlbumAsync(Album album);
    Task DeleteAlbumAsync(int id);
}
