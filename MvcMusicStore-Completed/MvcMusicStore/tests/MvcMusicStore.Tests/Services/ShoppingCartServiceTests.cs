using Moq;
using MvcMusicStore.Application.Services;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;
using Xunit;

namespace MvcMusicStore.Tests.Services;

public class ShoppingCartServiceTests
{
    private readonly Mock<ICartRepository> _mockCartRepository;
    private readonly Mock<IAlbumRepository> _mockAlbumRepository;
    private readonly Mock<IOrderRepository> _mockOrderRepository;
    private readonly ShoppingCartService _service;

    public ShoppingCartServiceTests()
    {
        _mockCartRepository = new Mock<ICartRepository>();
        _mockAlbumRepository = new Mock<IAlbumRepository>();
        _mockOrderRepository = new Mock<IOrderRepository>();
        _service = new ShoppingCartService(
            _mockCartRepository.Object,
            _mockAlbumRepository.Object,
            _mockOrderRepository.Object);
    }

    [Fact]
    public async Task GetCartItemsAsync_ReturnsCartItems()
    {
        // Arrange
        var cartId = "test-cart-id";
        var cartItems = new List<Cart>
        {
            new Cart { RecordId = 1, CartId = cartId, AlbumId = 1, Count = 2 },
            new Cart { RecordId = 2, CartId = cartId, AlbumId = 2, Count = 1 }
        };
        _mockCartRepository.Setup(r => r.GetCartItemsAsync(cartId)).ReturnsAsync(cartItems);

        // Act
        var result = await _service.GetCartItemsAsync(cartId);

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task AddToCartAsync_WhenItemNotInCart_AddsNewItem()
    {
        // Arrange
        var cartId = "test-cart-id";
        var albumId = 1;
        _mockCartRepository.Setup(r => r.GetCartItemAsync(cartId, albumId))
            .ReturnsAsync((Cart?)null);
        _mockCartRepository.Setup(r => r.AddCartItemAsync(It.IsAny<Cart>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.AddToCartAsync(cartId, albumId);

        // Assert
        _mockCartRepository.Verify(r => r.AddCartItemAsync(It.Is<Cart>(c =>
            c.CartId == cartId && c.AlbumId == albumId && c.Count == 1)), Times.Once);
    }

    [Fact]
    public async Task AddToCartAsync_WhenItemAlreadyInCart_IncrementsCount()
    {
        // Arrange
        var cartId = "test-cart-id";
        var albumId = 1;
        var existingItem = new Cart { RecordId = 1, CartId = cartId, AlbumId = albumId, Count = 1 };
        _mockCartRepository.Setup(r => r.GetCartItemAsync(cartId, albumId))
            .ReturnsAsync(existingItem);
        _mockCartRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _service.AddToCartAsync(cartId, albumId);

        // Assert
        Assert.Equal(2, existingItem.Count);
        _mockCartRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetCartCountAsync_ReturnsTotalCount()
    {
        // Arrange
        var cartId = "test-cart-id";
        var cartItems = new List<Cart>
        {
            new Cart { Count = 2 },
            new Cart { Count = 3 }
        };
        _mockCartRepository.Setup(r => r.GetCartItemsAsync(cartId)).ReturnsAsync(cartItems);

        // Act
        var result = await _service.GetCartCountAsync(cartId);

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public async Task GetCartTotalAsync_ReturnsCorrectTotal()
    {
        // Arrange
        var cartId = "test-cart-id";
        var album = new Album { Price = 9.99M };
        var cartItems = new List<Cart>
        {
            new Cart { Count = 2, Album = album },
            new Cart { Count = 1, Album = album }
        };
        _mockCartRepository.Setup(r => r.GetCartItemsAsync(cartId)).ReturnsAsync(cartItems);

        // Act
        var result = await _service.GetCartTotalAsync(cartId);

        // Assert
        Assert.Equal(29.97M, result);
    }

    [Fact]
    public async Task MigrateCartAsync_UpdatesCartIds()
    {
        // Arrange
        var oldCartId = "old-cart-id";
        var newCartId = "new-user-name";
        var cartItems = new List<Cart>
        {
            new Cart { CartId = oldCartId },
            new Cart { CartId = oldCartId }
        };
        _mockCartRepository.Setup(r => r.GetCartsByCartIdAsync(oldCartId))
            .ReturnsAsync(cartItems);
        _mockCartRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _service.MigrateCartAsync(oldCartId, newCartId);

        // Assert
        Assert.All(cartItems, item => Assert.Equal(newCartId, item.CartId));
        _mockCartRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
