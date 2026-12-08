using MvcMusicStore.Domain.Entities;
using Xunit;

namespace MvcMusicStore.Tests.Domain;

public class AlbumEntityTests
{
    [Fact]
    public void Album_DefaultConstructor_InitializesProperties()
    {
        // Arrange & Act
        var album = new Album();

        // Assert
        Assert.Equal(0, album.AlbumId);
        Assert.Equal(0, album.GenreId);
        Assert.Equal(0, album.ArtistId);
        Assert.Equal(string.Empty, album.Title);
        Assert.Equal(0m, album.Price);
        Assert.Null(album.AlbumArtUrl);
        Assert.Null(album.Genre);
        Assert.Null(album.Artist);
        Assert.NotNull(album.OrderDetails);
        Assert.Empty(album.OrderDetails);
    }

    [Fact]
    public void Album_SetTitle_ReturnsCorrectTitle()
    {
        // Arrange
        var album = new Album();

        // Act
        album.Title = "Test Album";

        // Assert
        Assert.Equal("Test Album", album.Title);
    }

    [Fact]
    public void Album_SetPrice_ReturnsCorrectPrice()
    {
        // Arrange
        var album = new Album();

        // Act
        album.Price = 9.99m;

        // Assert
        Assert.Equal(9.99m, album.Price);
    }

    [Fact]
    public void Album_SetAlbumArtUrl_ReturnsCorrectUrl()
    {
        // Arrange
        var album = new Album();

        // Act
        album.AlbumArtUrl = "https://example.com/art.jpg";

        // Assert
        Assert.Equal("https://example.com/art.jpg", album.AlbumArtUrl);
    }

    [Fact]
    public void Album_SetGenre_ReturnsCorrectGenre()
    {
        // Arrange
        var album = new Album();
        var genre = new Genre { GenreId = 1, Name = "Rock" };

        // Act
        album.Genre = genre;
        album.GenreId = 1;

        // Assert
        Assert.NotNull(album.Genre);
        Assert.Equal("Rock", album.Genre.Name);
        Assert.Equal(1, album.GenreId);
    }

    [Fact]
    public void Album_SetArtist_ReturnsCorrectArtist()
    {
        // Arrange
        var album = new Album();
        var artist = new Artist { ArtistId = 1, Name = "Test Artist" };

        // Act
        album.Artist = artist;
        album.ArtistId = 1;

        // Assert
        Assert.NotNull(album.Artist);
        Assert.Equal("Test Artist", album.Artist.Name);
        Assert.Equal(1, album.ArtistId);
    }

    [Fact]
    public void Album_AddOrderDetails_OrderDetailsListUpdated()
    {
        // Arrange
        var album = new Album { AlbumId = 1, Title = "Test Album" };
        var orderDetail = new OrderDetail { OrderDetailId = 1, AlbumId = 1, Quantity = 2 };

        // Act
        album.OrderDetails.Add(orderDetail);

        // Assert
        Assert.Single(album.OrderDetails);
        Assert.Equal(2, album.OrderDetails[0].Quantity);
    }

    [Fact]
    public void Album_NullAlbumArtUrl_IsAllowed()
    {
        // Arrange & Act
        var album = new Album { AlbumId = 1, Title = "Test", AlbumArtUrl = null };

        // Assert
        Assert.Null(album.AlbumArtUrl);
    }

    [Fact]
    public void Album_PriceZero_IsAllowed()
    {
        // Arrange & Act
        var album = new Album { Price = 0m };

        // Assert
        Assert.Equal(0m, album.Price);
    }

    [Fact]
    public void Album_FullPropertySet_AllPropertiesCorrect()
    {
        // Arrange & Act
        var album = new Album
        {
            AlbumId = 10,
            GenreId = 2,
            ArtistId = 3,
            Title = "Full Album",
            Price = 14.99m,
            AlbumArtUrl = "/images/album.jpg"
        };

        // Assert
        Assert.Equal(10, album.AlbumId);
        Assert.Equal(2, album.GenreId);
        Assert.Equal(3, album.ArtistId);
        Assert.Equal("Full Album", album.Title);
        Assert.Equal(14.99m, album.Price);
        Assert.Equal("/images/album.jpg", album.AlbumArtUrl);
    }
}
