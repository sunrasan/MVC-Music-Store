using Moq;
using MvcMusicStore.Application.Services;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;
using Xunit;

namespace MvcMusicStore.Tests.Services;

public class ArtistServiceTests
{
    private readonly Mock<IArtistRepository> _mockArtistRepository;
    private readonly ArtistService _service;

    public ArtistServiceTests()
    {
        _mockArtistRepository = new Mock<IArtistRepository>();
        _service = new ArtistService(_mockArtistRepository.Object);
    }

    [Fact]
    public async Task GetAllArtistsAsync_ReturnsAllArtists()
    {
        // Arrange
        var artists = new List<Artist>
        {
            new Artist { ArtistId = 1, Name = "The Beatles" },
            new Artist { ArtistId = 2, Name = "Led Zeppelin" },
            new Artist { ArtistId = 3, Name = "Pink Floyd" }
        };
        _mockArtistRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(artists);

        // Act
        var result = await _service.GetAllArtistsAsync();

        // Assert
        Assert.Equal(3, result.Count());
    }

    [Fact]
    public async Task GetAllArtistsAsync_WhenEmpty_ReturnsEmptyList()
    {
        // Arrange
        _mockArtistRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Artist>());

        // Act
        var result = await _service.GetAllArtistsAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetArtistByIdAsync_WithValidId_ReturnsArtist()
    {
        // Arrange
        var artist = new Artist { ArtistId = 1, Name = "The Beatles" };
        _mockArtistRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(artist);

        // Act
        var result = await _service.GetArtistByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ArtistId);
        Assert.Equal("The Beatles", result.Name);
    }

    [Fact]
    public async Task GetArtistByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        _mockArtistRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Artist?)null);

        // Act
        var result = await _service.GetArtistByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllArtistsAsync_CallsRepositoryOnce()
    {
        // Arrange
        _mockArtistRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Artist>());

        // Act
        await _service.GetAllArtistsAsync();

        // Assert
        _mockArtistRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetArtistByIdAsync_CallsRepositoryOnce()
    {
        // Arrange
        _mockArtistRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Artist?)null);

        // Act
        await _service.GetArtistByIdAsync(5);

        // Assert
        _mockArtistRepository.Verify(r => r.GetByIdAsync(5), Times.Once);
    }

    [Fact]
    public async Task GetAllArtistsAsync_ReturnsSingleArtist()
    {
        // Arrange
        var artists = new List<Artist>
        {
            new Artist { ArtistId = 1, Name = "Solo Artist" }
        };
        _mockArtistRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(artists);

        // Act
        var result = await _service.GetAllArtistsAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("Solo Artist", result.First().Name);
    }
}
