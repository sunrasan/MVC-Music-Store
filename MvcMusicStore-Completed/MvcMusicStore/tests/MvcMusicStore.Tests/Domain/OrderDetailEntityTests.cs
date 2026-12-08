using MvcMusicStore.Domain.Entities;
using Xunit;

namespace MvcMusicStore.Tests.Domain;

public class OrderDetailEntityTests
{
    [Fact]
    public void OrderDetail_DefaultConstructor_InitializesProperties()
    {
        // Arrange & Act
        var detail = new OrderDetail();

        // Assert
        Assert.Equal(0, detail.OrderDetailId);
        Assert.Equal(0, detail.OrderId);
        Assert.Equal(0, detail.AlbumId);
        Assert.Equal(0, detail.Quantity);
        Assert.Equal(0m, detail.UnitPrice);
        Assert.Null(detail.Album);
        Assert.Null(detail.Order);
    }

    [Fact]
    public void OrderDetail_SetAllProperties_ReturnsCorrectValues()
    {
        // Arrange & Act
        var detail = new OrderDetail
        {
            OrderDetailId = 1,
            OrderId = 10,
            AlbumId = 5,
            Quantity = 3,
            UnitPrice = 9.99m
        };

        // Assert
        Assert.Equal(1, detail.OrderDetailId);
        Assert.Equal(10, detail.OrderId);
        Assert.Equal(5, detail.AlbumId);
        Assert.Equal(3, detail.Quantity);
        Assert.Equal(9.99m, detail.UnitPrice);
    }

    [Fact]
    public void OrderDetail_SetAlbum_ReturnsCorrectAlbum()
    {
        // Arrange
        var detail = new OrderDetail();
        var album = new Album { AlbumId = 1, Title = "Test Album" };

        // Act
        detail.Album = album;

        // Assert
        Assert.NotNull(detail.Album);
        Assert.Equal("Test Album", detail.Album.Title);
    }

    [Fact]
    public void OrderDetail_SetOrder_ReturnsCorrectOrder()
    {
        // Arrange
        var detail = new OrderDetail();
        var order = new Order { OrderId = 1, Username = "testuser" };

        // Act
        detail.Order = order;

        // Assert
        Assert.NotNull(detail.Order);
        Assert.Equal("testuser", detail.Order.Username);
    }

    [Fact]
    public void OrderDetail_UnitPriceDecimalPrecision_IsCorrect()
    {
        // Arrange & Act
        var detail = new OrderDetail { UnitPrice = 14.99m };

        // Assert
        Assert.Equal(14.99m, detail.UnitPrice);
    }
}
