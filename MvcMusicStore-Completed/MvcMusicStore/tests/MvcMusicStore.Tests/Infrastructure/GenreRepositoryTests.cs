using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Infrastructure.Data;
using MvcMusicStore.Infrastructure.Repositories;
using Xunit;

namespace MvcMusicStore.Tests.Infrastructure;

public class GenreRepositoryTests : IDisposable
{
    private readonly MusicStoreDbContext _context;
    private readonly GenreRepository _repository;

    public GenreRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<MusicStoreDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new MusicStoreDbContext(options);
        _repository = new GenreRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllGenres()
    {
        // Arrange
        _context.Genres.AddRange(
            new Genre { GenreId = 1, Name = "Rock" },
            new Genre { GenreId = 2, Name = "Jazz" },
            new Genre { GenreId = 3, Name = "Pop" }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Equal(3, result.Count());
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
    public async Task GetByNameAsync_WithValidName_ReturnsGenre()
    {
        // Arrange
        _context.Genres.Add(new Genre { GenreId = 1, Name = "Rock" });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByNameAsync("Rock");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Rock", result.Name);
    }

    [Fact]
    public async Task GetByNameAsync_WithInvalidName_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByNameAsync("NonExistent");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsGenre()
    {
        // Arrange
        _context.Genres.Add(new Genre { GenreId = 1, Name = "Classical" });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.GenreId);
        Assert.Equal("Classical", result.Name);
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
    public async Task GetByNameAsync_WithAlbums_ReturnsGenreWithAlbums()
    {
        // Arrange
        var artist = new Artist { ArtistId = 1, Name = "Test Artist" };
        var genre = new Genre { GenreId = 1, Name = "Rock" };
        _context.Artists.Add(artist);
        _context.Genres.Add(genre);
        await _context.SaveChangesAsync();

        _context.Albums.Add(new Album
        {
            AlbumId = 1,
            Title = "Rock Album",
            GenreId = 1,
            ArtistId = 1,
            Price = 9.99m
        });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByNameAsync("Rock");

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.Albums);
    }
}
