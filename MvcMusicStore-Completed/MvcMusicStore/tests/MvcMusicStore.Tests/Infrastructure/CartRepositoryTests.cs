using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Infrastructure.Data;
using MvcMusicStore.Infrastructure.Repositories;
using Xunit;

namespace MvcMusicStore.Tests.Infrastructure;

public class CartRepositoryTests : IDisposable
{
    private readonly MusicStoreDbContext _context;
    private readonly CartRepository _repository;

    public CartRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<MusicStoreDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new MusicStoreDbContext(options);
        _repository = new CartRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    private async Task SeedAlbumAsync()
    {
        var genre = new Genre { GenreId = 1, Name = "Rock" };
        var artist = new Artist { ArtistId = 1, Name = "Test Artist" };
        _context.Genres.Add(genre);
        _context.Artists.Add(artist);
        _context.Albums.Add(new Album { AlbumId = 1, Title = "Test Album", GenreId = 1, ArtistId = 1, Price = 9.99m });
        await _context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetCartItemsAsync_ReturnsItemsForCartId()
    {
        // Arrange
        await SeedAlbumAsync();
        var cartId = "test-cart";
        _context.Carts.AddRange(
            new Cart { RecordId = 1, CartId = cartId, AlbumId = 1, Count = 2, DateCreated = DateTime.UtcNow },
            new Cart { RecordId = 2, CartId = "other-cart", AlbumId = 1, Count = 1, DateCreated = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetCartItemsAsync(cartId);

        // Assert
        Assert.Single(result);
        Assert.Equal(cartId, result[0].CartId);
    }

    [Fact]
    public async Task GetCartItemsAsync_WhenEmpty_ReturnsEmptyList()
    {
        // Act
        var result = await _repository.GetCartItemsAsync("empty-cart");

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCartItemAsync_WithValidCartIdAndAlbumId_ReturnsCartItem()
    {
        // Arrange
        await SeedAlbumAsync();
        var cartId = "test-cart";
        _context.Carts.Add(new Cart { RecordId = 1, CartId = cartId, AlbumId = 1, Count = 2, DateCreated = DateTime.UtcNow });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetCartItemAsync(cartId, 1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(cartId, result.CartId);
        Assert.Equal(1, result.AlbumId);
    }

    [Fact]
    public async Task GetCartItemAsync_WithInvalidCartId_ReturnsNull()
    {
        // Act
        var result = await _repository.GetCartItemAsync("nonexistent-cart", 1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddCartItemAsync_AddsItemToDatabase()
    {
        // Arrange
        await SeedAlbumAsync();
        var cartItem = new Cart { CartId = "test-cart", AlbumId = 1, Count = 1, DateCreated = DateTime.UtcNow };

        // Act
        await _repository.AddCartItemAsync(cartItem);

        // Assert
        Assert.Equal(1, await _context.Carts.CountAsync());
    }

    [Fact]
    public async Task RemoveCartItemAsync_RemovesItemFromDatabase()
    {
        // Arrange
        await SeedAlbumAsync();
        var cartItem = new Cart { RecordId = 1, CartId = "test-cart", AlbumId = 1, Count = 1, DateCreated = DateTime.UtcNow };
        _context.Carts.Add(cartItem);
        await _context.SaveChangesAsync();

        // Act
        await _repository.RemoveCartItemAsync(cartItem);

        // Assert
        Assert.Equal(0, await _context.Carts.CountAsync());
    }

    [Fact]
    public async Task GetCartsByCartIdAsync_ReturnsAllItemsForCartId()
    {
        // Arrange
        await SeedAlbumAsync();
        var cartId = "test-cart";
        _context.Carts.AddRange(
            new Cart { RecordId = 1, CartId = cartId, AlbumId = 1, Count = 2, DateCreated = DateTime.UtcNow },
            new Cart { RecordId = 2, CartId = cartId, AlbumId = 1, Count = 1, DateCreated = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetCartsByCartIdAsync(cartId);

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetCartItemByRecordIdAsync_WithValidIds_ReturnsCartItem()
    {
        // Arrange
        await SeedAlbumAsync();
        var cartId = "test-cart";
        _context.Carts.Add(new Cart { RecordId = 1, CartId = cartId, AlbumId = 1, Count = 2, DateCreated = DateTime.UtcNow });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetCartItemByRecordIdAsync(cartId, 1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.RecordId);
    }

    [Fact]
    public async Task GetCartItemByRecordIdAsync_WithInvalidRecordId_ReturnsNull()
    {
        // Act
        var result = await _repository.GetCartItemByRecordIdAsync("test-cart", 999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task SaveChangesAsync_PersistsChanges()
    {
        // Arrange
        await SeedAlbumAsync();
        var cartItem = new Cart { RecordId = 1, CartId = "test-cart", AlbumId = 1, Count = 1, DateCreated = DateTime.UtcNow };
        _context.Carts.Add(cartItem);
        await _context.SaveChangesAsync();

        // Act
        cartItem.Count = 5;
        await _repository.SaveChangesAsync();

        // Assert
        var updated = await _context.Carts.FindAsync(1);
        Assert.NotNull(updated);
        Assert.Equal(5, updated.Count);
    }

    [Fact]
    public async Task GetCartByRecordIdAsync_WithValidRecordId_ReturnsCartItem()
    {
        // Arrange
        await SeedAlbumAsync();
        _context.Carts.Add(new Cart { RecordId = 1, CartId = "test-cart", AlbumId = 1, Count = 2, DateCreated = DateTime.UtcNow });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetCartByRecordIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.RecordId);
    }

    [Fact]
    public async Task GetCartByRecordIdAsync_WithInvalidRecordId_ReturnsNull()
    {
        // Act
        var result = await _repository.GetCartByRecordIdAsync(999);

        // Assert
        Assert.Null(result);
    }
}
