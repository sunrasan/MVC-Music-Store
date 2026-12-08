using Moq;
using MvcMusicStore.Application.Services;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;
using Xunit;

namespace MvcMusicStore.Tests.Services;

public class AlbumServiceTests
{
    private readonly Mock<IAlbumRepository> _mockAlbumRepository;
    private readonly AlbumService _service;

    public AlbumServiceTests()
    {
        _mockAlbumRepository = new Mock<IAlbumRepository>();
        _service = new AlbumService(_mockAlbumRepository.Object);
    }

    [Fact]
    public async Task GetAllAlbumsAsync_ReturnsAllAlbums()
    {
        // Arrange
        var albums = new List<Album>
        {
            new Album { AlbumId = 1, Title = "Album 1" },
            new Album { AlbumId = 2, Title = "Album 2" }
        };
        _mockAlbumRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(albums);

        // Act
        var result = await _service.GetAllAlbumsAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAlbumByIdAsync_WithValidId_ReturnsAlbum()
    {
        // Arrange
        var album = new Album { AlbumId = 1, Title = "Test Album" };
        _mockAlbumRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(album);

        // Act
        var result = await _service.GetAlbumByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.AlbumId);
    }

    [Fact]
    public async Task GetAlbumByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        _mockAlbumRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Album?)null);

        // Act
        var result = await _service.GetAlbumByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAlbumAsync_AddsAndReturnsAlbum()
    {
        // Arrange
        var album = new Album { Title = "New Album", Price = 9.99M };
        _mockAlbumRepository.Setup(r => r.AddAsync(album)).ReturnsAsync(album);

        // Act
        var result = await _service.CreateAlbumAsync(album);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Album", result.Title);
        _mockAlbumRepository.Verify(r => r.AddAsync(album), Times.Once);
    }

    [Fact]
    public async Task DeleteAlbumAsync_CallsRepositoryDelete()
    {
        // Arrange
        _mockAlbumRepository.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

        // Act
        await _service.DeleteAlbumAsync(1);

        // Assert
        _mockAlbumRepository.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetTopSellingAlbumsAsync_ReturnsCorrectCount()
    {
        // Arrange
        var albums = new List<Album>
        {
            new Album { AlbumId = 1, Title = "Top Album 1" },
            new Album { AlbumId = 2, Title = "Top Album 2" },
            new Album { AlbumId = 3, Title = "Top Album 3" }
        };
        _mockAlbumRepository.Setup(r => r.GetTopSellingAsync(3)).ReturnsAsync(albums);

        // Act
        var result = await _service.GetTopSellingAlbumsAsync(3);

        // Assert
        Assert.Equal(3, result.Count());
    }
}
