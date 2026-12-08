using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Infrastructure.Data;
using MvcMusicStore.Infrastructure.Repositories;
using Xunit;

namespace MvcMusicStore.Tests.Infrastructure;

public class ArtistRepositoryTests : IDisposable
{
    private readonly MusicStoreDbContext _context;
    private readonly ArtistRepository _repository;

    public ArtistRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<MusicStoreDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new MusicStoreDbContext(options);
        _repository = new ArtistRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllArtists()
    {
        // Arrange
        _context.Artists.AddRange(
            new Artist { ArtistId = 1, Name = "The Beatles" },
            new Artist { ArtistId = 2, Name = "Led Zeppelin" },
            new Artist { ArtistId = 3, Name = "Pink Floyd" }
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
    public async Task GetByIdAsync_WithValidId_ReturnsArtist()
    {
        // Arrange
        _context.Artists.Add(new Artist { ArtistId = 1, Name = "The Beatles" });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ArtistId);
        Assert.Equal("The Beatles", result.Name);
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
    public async Task GetAllAsync_ReturnsSingleArtist()
    {
        // Arrange
        _context.Artists.Add(new Artist { ArtistId = 1, Name = "Solo Artist" });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("Solo Artist", result.First().Name);
    }
}
