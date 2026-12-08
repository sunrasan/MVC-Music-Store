using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MvcMusicStore.Application.Interfaces;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Web.Controllers;
using Xunit;

namespace MvcMusicStore.Tests.Controllers;

public class HomeControllerTests
{
    private readonly Mock<IAlbumService> _mockAlbumService;
    private readonly HomeController _controller;

    public HomeControllerTests()
    {
        _mockAlbumService = new Mock<IAlbumService>();
        _controller = new HomeController(_mockAlbumService.Object);
    }

    [Fact]
    public async Task Index_ReturnsViewWithTopSellingAlbums()
    {
        // Arrange
        var albums = new List<Album>
        {
            new Album { AlbumId = 1, Title = "Test Album 1", Price = 9.99M },
            new Album { AlbumId = 2, Title = "Test Album 2", Price = 8.99M }
        };
        _mockAlbumService.Setup(s => s.GetTopSellingAlbumsAsync(5))
            .ReturnsAsync(albums);

        // Act
        var result = await _controller.Index();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Album>>(viewResult.Model);
        Assert.Equal(2, model.Count());
    }

    [Fact]
    public async Task Index_CallsGetTopSellingAlbumsWithCount5()
    {
        // Arrange
        _mockAlbumService.Setup(s => s.GetTopSellingAlbumsAsync(5))
            .ReturnsAsync(new List<Album>());

        // Act
        await _controller.Index();

        // Assert
        _mockAlbumService.Verify(s => s.GetTopSellingAlbumsAsync(5), Times.Once);
    }
}
