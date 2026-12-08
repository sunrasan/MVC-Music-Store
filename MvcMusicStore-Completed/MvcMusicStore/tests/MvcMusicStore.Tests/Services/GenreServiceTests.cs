using Moq;
using MvcMusicStore.Application.Services;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;
using Xunit;

namespace MvcMusicStore.Tests.Services;

public class GenreServiceTests
{
    private readonly Mock<IGenreRepository> _mockGenreRepository;
    private readonly GenreService _service;

    public GenreServiceTests()
    {
        _mockGenreRepository = new Mock<IGenreRepository>();
        _service = new GenreService(_mockGenreRepository.Object);
    }

    [Fact]
    public async Task GetAllGenresAsync_ReturnsAllGenres()
    {
        // Arrange
        var genres = new List<Genre>
        {
            new Genre { GenreId = 1, Name = "Rock" },
            new Genre { GenreId = 2, Name = "Jazz" },
            new Genre { GenreId = 3, Name = "Pop" }
        };
        _mockGenreRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(genres);

        // Act
        var result = await _service.GetAllGenresAsync();

        // Assert
        Assert.Equal(3, result.Count());
    }

    [Fact]
    public async Task GetAllGenresAsync_WhenEmpty_ReturnsEmptyList()
    {
        // Arrange
        _mockGenreRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Genre>());

        // Act
        var result = await _service.GetAllGenresAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetGenreByNameAsync_WithValidName_ReturnsGenre()
    {
        // Arrange
        var genre = new Genre { GenreId = 1, Name = "Rock" };
        _mockGenreRepository.Setup(r => r.GetByNameAsync("Rock")).ReturnsAsync(genre);

        // Act
        var result = await _service.GetGenreByNameAsync("Rock");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Rock", result.Name);
        Assert.Equal(1, result.GenreId);
    }

    [Fact]
    public async Task GetGenreByNameAsync_WithInvalidName_ReturnsNull()
    {
        // Arrange
        _mockGenreRepository.Setup(r => r.GetByNameAsync("NonExistent")).ReturnsAsync((Genre?)null);

        // Act
        var result = await _service.GetGenreByNameAsync("NonExistent");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetGenreByIdAsync_WithValidId_ReturnsGenre()
    {
        // Arrange
        var genre = new Genre { GenreId = 5, Name = "Classical" };
        _mockGenreRepository.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(genre);

        // Act
        var result = await _service.GetGenreByIdAsync(5);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.GenreId);
        Assert.Equal("Classical", result.Name);
    }

    [Fact]
    public async Task GetGenreByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        _mockGenreRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Genre?)null);

        // Act
        var result = await _service.GetGenreByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetGenreByNameAsync_CallsRepositoryOnce()
    {
        // Arrange
        _mockGenreRepository.Setup(r => r.GetByNameAsync(It.IsAny<string>())).ReturnsAsync((Genre?)null);

        // Act
        await _service.GetGenreByNameAsync("Rock");

        // Assert
        _mockGenreRepository.Verify(r => r.GetByNameAsync("Rock"), Times.Once);
    }

    [Fact]
    public async Task GetAllGenresAsync_CallsRepositoryOnce()
    {
        // Arrange
        _mockGenreRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Genre>());

        // Act
        await _service.GetAllGenresAsync();

        // Assert
        _mockGenreRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetGenreByIdAsync_CallsRepositoryOnce()
    {
        // Arrange
        _mockGenreRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Genre?)null);

        // Act
        await _service.GetGenreByIdAsync(1);

        // Assert
        _mockGenreRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetAllGenresAsync_ReturnsGenresWithAlbums()
    {
        // Arrange
        var genres = new List<Genre>
        {
            new Genre
            {
                GenreId = 1,
                Name = "Rock",
                Albums = new List<Album>
                {
                    new Album { AlbumId = 1, Title = "Rock Album" }
                }
            }
        };
        _mockGenreRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(genres);

        // Act
        var result = await _service.GetAllGenresAsync();

        // Assert
        var genreList = result.ToList();
        Assert.Single(genreList);
        Assert.Single(genreList[0].Albums);
    }
}
