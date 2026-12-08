using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Moq;
using MvcMusicStore.Application.Interfaces;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Web.Controllers;
using Xunit;

namespace MvcMusicStore.Tests.Controllers;

public class StoreManagerControllerTests
{
    private readonly Mock<IAlbumService> _mockAlbumService;
    private readonly Mock<IGenreService> _mockGenreService;
    private readonly Mock<IArtistService> _mockArtistService;
    private readonly StoreManagerController _controller;

    public StoreManagerControllerTests()
    {
        _mockAlbumService = new Mock<IAlbumService>();
        _mockGenreService = new Mock<IGenreService>();
        _mockArtistService = new Mock<IArtistService>();
        _controller = new StoreManagerController(
            _mockAlbumService.Object,
            _mockGenreService.Object,
            _mockArtistService.Object);
    }

    [Fact]
    public async Task Index_ReturnsViewWithAllAlbums()
    {
        // Arrange
        var albums = new List<Album>
        {
            new Album { AlbumId = 1, Title = "Album 1" },
            new Album { AlbumId = 2, Title = "Album 2" }
        };
        _mockAlbumService.Setup(s => s.GetAllAlbumsAsync()).ReturnsAsync(albums);

        // Act
        var result = await _controller.Index();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Album>>(viewResult.Model);
        Assert.Equal(2, model.Count());
    }

    [Fact]
    public async Task Details_WithValidId_ReturnsViewWithAlbum()
    {
        // Arrange
        var album = new Album { AlbumId = 1, Title = "Test Album" };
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

    [Fact]
    public async Task Create_GET_ReturnsViewWithSelectLists()
    {
        // Arrange
        var genres = new List<Genre> { new Genre { GenreId = 1, Name = "Rock" } };
        var artists = new List<Artist> { new Artist { ArtistId = 1, Name = "Artist 1" } };
        _mockGenreService.Setup(s => s.GetAllGenresAsync()).ReturnsAsync(genres);
        _mockArtistService.Setup(s => s.GetAllArtistsAsync()).ReturnsAsync(artists);

        // Act
        var result = await _controller.Create();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.NotNull(_controller.ViewBag.GenreId);
        Assert.NotNull(_controller.ViewBag.ArtistId);
    }

    [Fact]
    public async Task Create_POST_WithValidModel_RedirectsToIndex()
    {
        // Arrange
        var album = new Album { Title = "New Album", Price = 9.99m, GenreId = 1, ArtistId = 1 };
        _mockAlbumService.Setup(s => s.CreateAlbumAsync(album)).ReturnsAsync(album);

        // Act
        var result = await _controller.Create(album);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
    }

    [Fact]
    public async Task Create_POST_WithInvalidModel_ReturnsViewWithAlbum()
    {
        // Arrange
        var album = new Album { GenreId = 1, ArtistId = 1 };
        _controller.ModelState.AddModelError("Title", "Title is required");
        var genres = new List<Genre> { new Genre { GenreId = 1, Name = "Rock" } };
        var artists = new List<Artist> { new Artist { ArtistId = 1, Name = "Artist 1" } };
        _mockGenreService.Setup(s => s.GetAllGenresAsync()).ReturnsAsync(genres);
        _mockArtistService.Setup(s => s.GetAllArtistsAsync()).ReturnsAsync(artists);

        // Act
        var result = await _controller.Create(album);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Equal(album, viewResult.Model);
    }

    [Fact]
    public async Task Edit_GET_WithValidId_ReturnsViewWithAlbum()
    {
        // Arrange
        var album = new Album { AlbumId = 1, Title = "Test Album", GenreId = 1, ArtistId = 1 };
        var genres = new List<Genre> { new Genre { GenreId = 1, Name = "Rock" } };
        var artists = new List<Artist> { new Artist { ArtistId = 1, Name = "Artist 1" } };
        _mockAlbumService.Setup(s => s.GetAlbumByIdAsync(1)).ReturnsAsync(album);
        _mockGenreService.Setup(s => s.GetAllGenresAsync()).ReturnsAsync(genres);
        _mockArtistService.Setup(s => s.GetAllArtistsAsync()).ReturnsAsync(artists);

        // Act
        var result = await _controller.Edit(1);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<Album>(viewResult.Model);
        Assert.Equal(1, model.AlbumId);
    }

    [Fact]
    public async Task Edit_GET_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        _mockAlbumService.Setup(s => s.GetAlbumByIdAsync(999)).ReturnsAsync((Album?)null);

        // Act
        var result = await _controller.Edit(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Edit_POST_WithValidModel_RedirectsToIndex()
    {
        // Arrange
        var album = new Album { AlbumId = 1, Title = "Updated Album", Price = 12.99m, GenreId = 1, ArtistId = 1 };
        _mockAlbumService.Setup(s => s.UpdateAlbumAsync(album)).ReturnsAsync(album);

        // Act
        var result = await _controller.Edit(1, album);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
    }

    [Fact]
    public async Task Edit_POST_WithMismatchedId_ReturnsNotFound()
    {
        // Arrange
        var album = new Album { AlbumId = 2, Title = "Album" };

        // Act
        var result = await _controller.Edit(1, album);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Edit_POST_WithInvalidModel_ReturnsViewWithAlbum()
    {
        // Arrange
        var album = new Album { AlbumId = 1, GenreId = 1, ArtistId = 1 };
        _controller.ModelState.AddModelError("Title", "Title is required");
        var genres = new List<Genre> { new Genre { GenreId = 1, Name = "Rock" } };
        var artists = new List<Artist> { new Artist { ArtistId = 1, Name = "Artist 1" } };
        _mockGenreService.Setup(s => s.GetAllGenresAsync()).ReturnsAsync(genres);
        _mockArtistService.Setup(s => s.GetAllArtistsAsync()).ReturnsAsync(artists);

        // Act
        var result = await _controller.Edit(1, album);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Equal(album, viewResult.Model);
    }

    [Fact]
    public async Task Delete_GET_WithValidId_ReturnsViewWithAlbum()
    {
        // Arrange
        var album = new Album { AlbumId = 1, Title = "Album to Delete" };
        _mockAlbumService.Setup(s => s.GetAlbumByIdAsync(1)).ReturnsAsync(album);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<Album>(viewResult.Model);
        Assert.Equal("Album to Delete", model.Title);
    }

    [Fact]
    public async Task Delete_GET_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        _mockAlbumService.Setup(s => s.GetAlbumByIdAsync(999)).ReturnsAsync((Album?)null);

        // Act
        var result = await _controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteConfirmed_POST_RedirectsToIndex()
    {
        // Arrange
        _mockAlbumService.Setup(s => s.DeleteAlbumAsync(1)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteConfirmed(1);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        _mockAlbumService.Verify(s => s.DeleteAlbumAsync(1), Times.Once);
    }
}
