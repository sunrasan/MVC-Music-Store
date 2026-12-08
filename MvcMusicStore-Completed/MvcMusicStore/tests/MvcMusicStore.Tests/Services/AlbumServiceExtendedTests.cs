using Moq;
using MvcMusicStore.Application.Services;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;
using Xunit;

namespace MvcMusicStore.Tests.Services;

public class AlbumServiceExtendedTests
{
    private readonly Mock<IAlbumRepository> _mockAlbumRepository;
    private readonly AlbumService _service;

    public AlbumServiceExtendedTests()
    {
        _mockAlbumRepository = new Mock<IAlbumRepository>();
        _service = new AlbumService(_mockAlbumRepository.Object);
    }

    [Fact]
    public async Task UpdateAlbumAsync_UpdatesAndReturnsAlbum()
    {
        // Arrange
        var album = new Album { AlbumId = 1, Title = "Updated Album", Price = 12.99m };
        _mockAlbumRepository.Setup(r => r.UpdateAsync(album)).ReturnsAsync(album);

        // Act
        var result = await _service.UpdateAlbumAsync(album);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Album", result.Title);
        Assert.Equal(12.99m, result.Price);
        _mockAlbumRepository.Verify(r => r.UpdateAsync(album), Times.Once);
    }

    [Fact]
    public async Task GetAllAlbumsAsync_ReturnsAlbumsWithGenreAndArtist()
    {
        // Arrange
        var albums = new List<Album>
        {
            new Album
            {
                AlbumId = 1,
                Title = "Album 1",
                Genre = new Genre { GenreId = 1, Name = "Rock" },
                Artist = new Artist { ArtistId = 1, Name = "Artist 1" }
            }
        };
        _mockAlbumRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(albums);

        // Act
        var result = await _service.GetAllAlbumsAsync();

        // Assert
        var albumList = result.ToList();
        Assert.Single(albumList);
        Assert.NotNull(albumList[0].Genre);
        Assert.NotNull(albumList[0].Artist);
    }

    [Fact]
    public async Task GetTopSellingAlbumsAsync_WithZeroCount_ReturnsEmpty()
    {
        // Arrange
        _mockAlbumRepository.Setup(r => r.GetTopSellingAsync(0)).ReturnsAsync(new List<Album>());

        // Act
        var result = await _service.GetTopSellingAlbumsAsync(0);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetTopSellingAlbumsAsync_WithLargeCount_ReturnsAvailableAlbums()
    {
        // Arrange
        var albums = new List<Album>
        {
            new Album { AlbumId = 1, Title = "Album 1" },
            new Album { AlbumId = 2, Title = "Album 2" }
        };
        _mockAlbumRepository.Setup(r => r.GetTopSellingAsync(100)).ReturnsAsync(albums);

        // Act
        var result = await _service.GetTopSellingAlbumsAsync(100);

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task CreateAlbumAsync_WithFullAlbumData_CreatesSuccessfully()
    {
        // Arrange
        var album = new Album
        {
            Title = "New Album",
            Price = 9.99m,
            GenreId = 1,
            ArtistId = 1,
            AlbumArtUrl = "/images/new.jpg"
        };
        _mockAlbumRepository.Setup(r => r.AddAsync(album)).ReturnsAsync(album);

        // Act
        var result = await _service.CreateAlbumAsync(album);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Album", result.Title);
        Assert.Equal(9.99m, result.Price);
    }

    [Fact]
    public async Task DeleteAlbumAsync_WithValidId_CallsDeleteOnce()
    {
        // Arrange
        _mockAlbumRepository.Setup(r => r.DeleteAsync(5)).Returns(Task.CompletedTask);

        // Act
        await _service.DeleteAlbumAsync(5);

        // Assert
        _mockAlbumRepository.Verify(r => r.DeleteAsync(5), Times.Once);
    }

    [Fact]
    public async Task GetAllAlbumsAsync_WhenEmpty_ReturnsEmptyList()
    {
        // Arrange
        _mockAlbumRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Album>());

        // Act
        var result = await _service.GetAllAlbumsAsync();

        // Assert
        Assert.Empty(result);
    }
}
