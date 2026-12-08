using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Domain.Interfaces;

public interface IAlbumRepository
{
    Task<IEnumerable<Album>> GetAllAsync();
    Task<IEnumerable<Album>> GetTopSellingAsync(int count);
    Task<Album?> GetByIdAsync(int id);
    Task<Album> AddAsync(Album album);
    Task<Album> UpdateAsync(Album album);
    Task DeleteAsync(int id);
}
