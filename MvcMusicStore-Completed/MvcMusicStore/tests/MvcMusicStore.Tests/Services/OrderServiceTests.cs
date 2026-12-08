using Moq;
using MvcMusicStore.Application.Services;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;
using Xunit;

namespace MvcMusicStore.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _mockOrderRepository;
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _mockOrderRepository = new Mock<IOrderRepository>();
        _service = new OrderService(_mockOrderRepository.Object);
    }

    [Fact]
    public async Task GetOrderByIdAsync_WithValidId_ReturnsOrder()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 1,
            Username = "testuser",
            FirstName = "John",
            LastName = "Doe",
            Total = 29.97m
        };
        _mockOrderRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(order);

        // Act
        var result = await _service.GetOrderByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.OrderId);
        Assert.Equal("testuser", result.Username);
    }

    [Fact]
    public async Task GetOrderByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        _mockOrderRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Order?)null);

        // Act
        var result = await _service.GetOrderByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task OrderBelongsToUserAsync_WhenOrderBelongsToUser_ReturnsTrue()
    {
        // Arrange
        _mockOrderRepository.Setup(r => r.OrderBelongsToUserAsync(1, "testuser")).ReturnsAsync(true);

        // Act
        var result = await _service.OrderBelongsToUserAsync(1, "testuser");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task OrderBelongsToUserAsync_WhenOrderDoesNotBelongToUser_ReturnsFalse()
    {
        // Arrange
        _mockOrderRepository.Setup(r => r.OrderBelongsToUserAsync(1, "otheruser")).ReturnsAsync(false);

        // Act
        var result = await _service.OrderBelongsToUserAsync(1, "otheruser");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetOrderByIdAsync_CallsRepositoryOnce()
    {
        // Arrange
        _mockOrderRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Order?)null);

        // Act
        await _service.GetOrderByIdAsync(1);

        // Assert
        _mockOrderRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task OrderBelongsToUserAsync_CallsRepositoryOnce()
    {
        // Arrange
        _mockOrderRepository.Setup(r => r.OrderBelongsToUserAsync(It.IsAny<int>(), It.IsAny<string>()))
            .ReturnsAsync(false);

        // Act
        await _service.OrderBelongsToUserAsync(5, "user1");

        // Assert
        _mockOrderRepository.Verify(r => r.OrderBelongsToUserAsync(5, "user1"), Times.Once);
    }

    [Fact]
    public async Task GetOrderByIdAsync_WithOrderDetails_ReturnsOrderWithDetails()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 1,
            Username = "testuser",
            OrderDetails = new List<OrderDetail>
            {
                new OrderDetail { OrderDetailId = 1, AlbumId = 1, Quantity = 2, UnitPrice = 9.99m }
            }
        };
        _mockOrderRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(order);

        // Act
        var result = await _service.GetOrderByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.OrderDetails);
        Assert.Equal(2, result.OrderDetails[0].Quantity);
    }
}
