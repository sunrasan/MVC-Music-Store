using Moq;
using MvcMusicStore.Application.Services;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;
using Xunit;

namespace MvcMusicStore.Tests.Services;

public class ShoppingCartServiceExtendedTests
{
    private readonly Mock<ICartRepository> _mockCartRepository;
    private readonly Mock<IAlbumRepository> _mockAlbumRepository;
    private readonly Mock<IOrderRepository> _mockOrderRepository;
    private readonly ShoppingCartService _service;

    public ShoppingCartServiceExtendedTests()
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
    public async Task RemoveFromCartAsync_WhenCountGreaterThanOne_DecrementsCount()
    {
        // Arrange
        var cartId = "test-cart";
        var recordId = 1;
        var cartItem = new Cart { RecordId = recordId, CartId = cartId, AlbumId = 1, Count = 3 };
        _mockCartRepository.Setup(r => r.GetCartItemByRecordIdAsync(cartId, recordId))
            .ReturnsAsync(cartItem);
        _mockCartRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _service.RemoveFromCartAsync(cartId, recordId);

        // Assert
        Assert.Equal(2, result);
        Assert.Equal(2, cartItem.Count);
        _mockCartRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task RemoveFromCartAsync_WhenCountIsOne_RemovesItem()
    {
        // Arrange
        var cartId = "test-cart";
        var recordId = 1;
        var cartItem = new Cart { RecordId = recordId, CartId = cartId, AlbumId = 1, Count = 1 };
        _mockCartRepository.Setup(r => r.GetCartItemByRecordIdAsync(cartId, recordId))
            .ReturnsAsync(cartItem);
        _mockCartRepository.Setup(r => r.RemoveCartItemAsync(cartItem)).Returns(Task.CompletedTask);

        // Act
        var result = await _service.RemoveFromCartAsync(cartId, recordId);

        // Assert
        Assert.Equal(0, result);
        _mockCartRepository.Verify(r => r.RemoveCartItemAsync(cartItem), Times.Once);
    }

    [Fact]
    public async Task RemoveFromCartAsync_WhenItemNotFound_ReturnsZero()
    {
        // Arrange
        var cartId = "test-cart";
        var recordId = 999;
        _mockCartRepository.Setup(r => r.GetCartItemByRecordIdAsync(cartId, recordId))
            .ReturnsAsync((Cart?)null);

        // Act
        var result = await _service.RemoveFromCartAsync(cartId, recordId);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public async Task EmptyCartAsync_RemovesAllItems()
    {
        // Arrange
        var cartId = "test-cart";
        var cartItems = new List<Cart>
        {
            new Cart { RecordId = 1, CartId = cartId },
            new Cart { RecordId = 2, CartId = cartId },
            new Cart { RecordId = 3, CartId = cartId }
        };
        _mockCartRepository.Setup(r => r.GetCartsByCartIdAsync(cartId)).ReturnsAsync(cartItems);
        _mockCartRepository.Setup(r => r.RemoveCartItemAsync(It.IsAny<Cart>())).Returns(Task.CompletedTask);

        // Act
        await _service.EmptyCartAsync(cartId);

        // Assert
        _mockCartRepository.Verify(r => r.RemoveCartItemAsync(It.IsAny<Cart>()), Times.Exactly(3));
    }

    [Fact]
    public async Task EmptyCartAsync_WhenCartEmpty_DoesNotCallRemove()
    {
        // Arrange
        var cartId = "empty-cart";
        _mockCartRepository.Setup(r => r.GetCartsByCartIdAsync(cartId))
            .ReturnsAsync(new List<Cart>());

        // Act
        await _service.EmptyCartAsync(cartId);

        // Assert
        _mockCartRepository.Verify(r => r.RemoveCartItemAsync(It.IsAny<Cart>()), Times.Never);
    }

    [Fact]
    public async Task GetCartCountAsync_WithEmptyCart_ReturnsZero()
    {
        // Arrange
        var cartId = "empty-cart";
        _mockCartRepository.Setup(r => r.GetCartItemsAsync(cartId)).ReturnsAsync(new List<Cart>());

        // Act
        var result = await _service.GetCartCountAsync(cartId);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public async Task GetCartTotalAsync_WithNullAlbum_ReturnsZeroForThatItem()
    {
        // Arrange
        var cartId = "test-cart";
        var cartItems = new List<Cart>
        {
            new Cart { Count = 2, Album = null },
            new Cart { Count = 1, Album = new Album { Price = 9.99m } }
        };
        _mockCartRepository.Setup(r => r.GetCartItemsAsync(cartId)).ReturnsAsync(cartItems);

        // Act
        var result = await _service.GetCartTotalAsync(cartId);

        // Assert
        Assert.Equal(9.99m, result);
    }

    [Fact]
    public async Task GetCartTotalAsync_WithEmptyCart_ReturnsZero()
    {
        // Arrange
        var cartId = "empty-cart";
        _mockCartRepository.Setup(r => r.GetCartItemsAsync(cartId)).ReturnsAsync(new List<Cart>());

        // Act
        var result = await _service.GetCartTotalAsync(cartId);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public async Task CreateOrderAsync_CreatesOrderWithDetails()
    {
        // Arrange
        var cartId = "test-cart";
        var album = new Album { AlbumId = 1, Price = 9.99m };
        var cartItems = new List<Cart>
        {
            new Cart { RecordId = 1, CartId = cartId, AlbumId = 1, Count = 2, Album = album }
        };
        var order = new Order
        {
            Username = "testuser",
            FirstName = "John",
            LastName = "Doe",
            Address = "123 Main St",
            City = "Springfield",
            State = "IL",
            PostalCode = "62701",
            Country = "USA",
            Phone = "555-1234",
            Email = "john@example.com"
        };

        _mockCartRepository.Setup(r => r.GetCartItemsAsync(cartId)).ReturnsAsync(cartItems);
        _mockOrderRepository.Setup(r => r.AddAsync(order)).Returns(Task.CompletedTask);
        _mockOrderRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
        _mockCartRepository.Setup(r => r.GetCartsByCartIdAsync(cartId)).ReturnsAsync(cartItems);
        _mockCartRepository.Setup(r => r.RemoveCartItemAsync(It.IsAny<Cart>())).Returns(Task.CompletedTask);

        // Act
        var orderId = await _service.CreateOrderAsync(cartId, order);

        // Assert
        _mockOrderRepository.Verify(r => r.AddAsync(order), Times.Once);
        Assert.Equal(19.98m, order.Total);
    }

    [Fact]
    public async Task MigrateCartAsync_WithMultipleItems_UpdatesAllCartIds()
    {
        // Arrange
        var oldCartId = "old-cart";
        var newCartId = "new-user";
        var cartItems = new List<Cart>
        {
            new Cart { CartId = oldCartId, AlbumId = 1 },
            new Cart { CartId = oldCartId, AlbumId = 2 },
            new Cart { CartId = oldCartId, AlbumId = 3 }
        };
        _mockCartRepository.Setup(r => r.GetCartsByCartIdAsync(oldCartId)).ReturnsAsync(cartItems);
        _mockCartRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _service.MigrateCartAsync(oldCartId, newCartId);

        // Assert
        Assert.All(cartItems, item => Assert.Equal(newCartId, item.CartId));
        _mockCartRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
