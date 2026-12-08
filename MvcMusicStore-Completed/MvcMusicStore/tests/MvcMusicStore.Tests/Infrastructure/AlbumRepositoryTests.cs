using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Infrastructure.Data;
using MvcMusicStore.Infrastructure.Repositories;
using Xunit;

namespace MvcMusicStore.Tests.Infrastructure;

public class AlbumRepositoryTests : IDisposable
{
    private readonly MusicStoreDbContext _context;
    private readonly AlbumRepository _repository;

    public AlbumRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<MusicStoreDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new MusicStoreDbContext(options);
        _repository = new AlbumRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    private async Task SeedDataAsync()
    {
        var genre = new Genre { GenreId = 1, Name = "Rock" };
        var artist = new Artist { ArtistId = 1, Name = "Test Artist" };
        _context.Genres.Add(genre);
        _context.Artists.Add(artist);
        await _context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllAlbums()
    {
        // Arrange
        await SeedDataAsync();
        _context.Albums.AddRange(
            new Album { AlbumId = 1, Title = "Album 1", GenreId = 1, ArtistId = 1, Price = 9.99m },
            new Album { AlbumId = 2, Title = "Album 2", GenreId = 1, ArtistId = 1, Price = 12.99m }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllAsync_WhenEmpty_ReturnsEmptyList()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsAlbum()
    {
        // Arrange
        await SeedDataAsync();
        _context.Albums.Add(new Album { AlbumId = 1, Title = "Test Album", GenreId = 1, ArtistId = 1, Price = 9.99m });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.AlbumId);
        Assert.Equal("Test Album", result.Title);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_AddsAlbumToDatabase()
    {
        // Arrange
        await SeedDataAsync();
        var album = new Album { Title = "New Album", GenreId = 1, ArtistId = 1, Price = 9.99m };

        // Act
        var result = await _repository.AddAsync(album);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Album", result.Title);
        Assert.Equal(1, await _context.Albums.CountAsync());
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_RemovesAlbum()
    {
        // Arrange
        await SeedDataAsync();
        _context.Albums.Add(new Album { AlbumId = 1, Title = "Album to Delete", GenreId = 1, ArtistId = 1, Price = 9.99m });
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(1);

        // Assert
        Assert.Equal(0, await _context.Albums.CountAsync());
    }

    [Fact]
    public async Task DeleteAsync_WithInvalidId_DoesNotThrow()
    {
        // Act & Assert (should not throw)
        await _repository.DeleteAsync(999);
        Assert.Equal(0, await _context.Albums.CountAsync());
    }

    [Fact]
    public async Task UpdateAsync_UpdatesAlbumInDatabase()
    {
        // Arrange
        await SeedDataAsync();
        var album = new Album { AlbumId = 1, Title = "Original Title", GenreId = 1, ArtistId = 1, Price = 9.99m };
        _context.Albums.Add(album);
        await _context.SaveChangesAsync();

        // Act
        album.Title = "Updated Title";
        album.Price = 14.99m;
        var result = await _repository.UpdateAsync(album);

        // Assert
        Assert.Equal("Updated Title", result.Title);
        Assert.Equal(14.99m, result.Price);
    }

    [Fact]
    public async Task GetTopSellingAsync_ReturnsCorrectCount()
    {
        // Arrange
        await SeedDataAsync();
        _context.Albums.AddRange(
            new Album { AlbumId = 1, Title = "Album 1", GenreId = 1, ArtistId = 1, Price = 9.99m },
            new Album { AlbumId = 2, Title = "Album 2", GenreId = 1, ArtistId = 1, Price = 12.99m },
            new Album { AlbumId = 3, Title = "Album 3", GenreId = 1, ArtistId = 1, Price = 7.99m }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetTopSellingAsync(2);

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByIdAsync_IncludesGenreAndArtist()
    {
        // Arrange
        await SeedDataAsync();
        _context.Albums.Add(new Album { AlbumId = 1, Title = "Test Album", GenreId = 1, ArtistId = 1, Price = 9.99m });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Genre);
        Assert.NotNull(result.Artist);
        Assert.Equal("Rock", result.Genre.Name);
        Assert.Equal("Test Artist", result.Artist.Name);
    }
}
