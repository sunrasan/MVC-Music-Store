using MvcMusicStore.Application.Interfaces;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;

namespace MvcMusicStore.Application.Services;

public class AlbumService : IAlbumService
{
    private readonly IAlbumRepository _albumRepository;

    public AlbumService(IAlbumRepository albumRepository)
    {
        _albumRepository = albumRepository;
    }

    public async Task<IEnumerable<Album>> GetAllAlbumsAsync()
    {
        return await _albumRepository.GetAllAsync();
    }

    public async Task<IEnumerable<Album>> GetTopSellingAlbumsAsync(int count)
    {
        return await _albumRepository.GetTopSellingAsync(count);
    }

    public async Task<Album?> GetAlbumByIdAsync(int id)
    {
        return await _albumRepository.GetByIdAsync(id);
    }

    public async Task<Album> CreateAlbumAsync(Album album)
    {
        return await _albumRepository.AddAsync(album);
    }

    public async Task<Album> UpdateAlbumAsync(Album album)
    {
        return await _albumRepository.UpdateAsync(album);
    }

    public async Task DeleteAlbumAsync(int id)
    {
        await _albumRepository.DeleteAsync(id);
    }
}
