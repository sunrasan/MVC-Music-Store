using MvcMusicStore.Domain.Entities;
using Xunit;

namespace MvcMusicStore.Tests.Domain;

public class CartEntityTests
{
    [Fact]
    public void Cart_DefaultConstructor_InitializesProperties()
    {
        // Arrange & Act
        var cart = new Cart();

        // Assert
        Assert.Equal(0, cart.RecordId);
        Assert.Equal(string.Empty, cart.CartId);
        Assert.Equal(0, cart.AlbumId);
        Assert.Equal(0, cart.Count);
        Assert.Null(cart.Album);
    }

    [Fact]
    public void Cart_SetCartId_ReturnsCorrectCartId()
    {
        // Arrange
        var cart = new Cart();

        // Act
        cart.CartId = "test-cart-123";

        // Assert
        Assert.Equal("test-cart-123", cart.CartId);
    }

    [Fact]
    public void Cart_SetCount_ReturnsCorrectCount()
    {
        // Arrange
        var cart = new Cart();

        // Act
        cart.Count = 3;

        // Assert
        Assert.Equal(3, cart.Count);
    }

    [Fact]
    public void Cart_SetAlbum_ReturnsCorrectAlbum()
    {
        // Arrange
        var cart = new Cart();
        var album = new Album { AlbumId = 1, Title = "Test Album", Price = 9.99m };

        // Act
        cart.Album = album;
        cart.AlbumId = 1;

        // Assert
        Assert.NotNull(cart.Album);
        Assert.Equal("Test Album", cart.Album.Title);
        Assert.Equal(1, cart.AlbumId);
    }

    [Fact]
    public void Cart_SetDateCreated_ReturnsCorrectDate()
    {
        // Arrange
        var cart = new Cart();
        var date = new DateTime(2024, 6, 15, 10, 30, 0, DateTimeKind.Utc);

        // Act
        cart.DateCreated = date;

        // Assert
        Assert.Equal(date, cart.DateCreated);
    }

    [Fact]
    public void Cart_FullPropertySet_AllPropertiesCorrect()
    {
        // Arrange & Act
        var cart = new Cart
        {
            RecordId = 5,
            CartId = "user-cart",
            AlbumId = 10,
            Count = 2,
            DateCreated = DateTime.UtcNow
        };

        // Assert
        Assert.Equal(5, cart.RecordId);
        Assert.Equal("user-cart", cart.CartId);
        Assert.Equal(10, cart.AlbumId);
        Assert.Equal(2, cart.Count);
    }
}
