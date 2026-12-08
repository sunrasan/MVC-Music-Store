using Microsoft.AspNetCore.Mvc;
using Moq;
using MvcMusicStore.Application.Interfaces;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Web.Controllers;
using Xunit;

namespace MvcMusicStore.Tests.Controllers;

public class StoreControllerTests
{
    private readonly Mock<IGenreService> _mockGenreService;
    private readonly Mock<IAlbumService> _mockAlbumService;
    private readonly StoreController _controller;

    public StoreControllerTests()
    {
        _mockGenreService = new Mock<IGenreService>();
        _mockAlbumService = new Mock<IAlbumService>();
        _controller = new StoreController(_mockGenreService.Object, _mockAlbumService.Object);
    }

    [Fact]
    public async Task Index_ReturnsViewWithAllGenres()
    {
        // Arrange
        var genres = new List<Genre>
        {
            new Genre { GenreId = 1, Name = "Rock" },
            new Genre { GenreId = 2, Name = "Jazz" }
        };
        _mockGenreService.Setup(s => s.GetAllGenresAsync()).ReturnsAsync(genres);

        // Act
        var result = await _controller.Index();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Genre>>(viewResult.Model);
        Assert.Equal(2, model.Count());
    }

    [Fact]
    public async Task Browse_WithValidGenre_ReturnsViewWithGenre()
    {
        // Arrange
        var genre = new Genre { GenreId = 1, Name = "Rock", Albums = new List<Album>() };
        _mockGenreService.Setup(s => s.GetGenreByNameAsync("Rock")).ReturnsAsync(genre);

        // Act
        var result = await _controller.Browse("Rock");

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<Genre>(viewResult.Model);
        Assert.Equal("Rock", model.Name);
    }

    [Fact]
    public async Task Browse_WithInvalidGenre_ReturnsNotFound()
    {
        // Arrange
        _mockGenreService.Setup(s => s.GetGenreByNameAsync("Unknown")).ReturnsAsync((Genre?)null);

        // Act
        var result = await _controller.Browse("Unknown");

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Details_WithValidId_ReturnsViewWithAlbum()
    {
        // Arrange
        var album = new Album { AlbumId = 1, Title = "Test Album", Price = 9.99M };
        _mockAlbumService.Setup(s => s.GetAlbumByIdAsync(1)).ReturnsAsync(album);

        // Act
        var result = await _controller.Details(1);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<Album>(viewResult.Model);
        Assert.Equal(1, model.AlbumId);
    }

    [Fact]
    public async Task Details_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        _mockAlbumService.Setup(s => s.GetAlbumByIdAsync(999)).ReturnsAsync((Album?)null);

        // Act
        var result = await _controller.Details(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
