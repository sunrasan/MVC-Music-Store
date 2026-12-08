using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Infrastructure.Data;
using MvcMusicStore.Infrastructure.Repositories;
using Xunit;

namespace MvcMusicStore.Tests.Infrastructure;

public class OrderRepositoryTests : IDisposable
{
    private readonly MusicStoreDbContext _context;
    private readonly OrderRepository _repository;

    public OrderRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<MusicStoreDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new MusicStoreDbContext(options);
        _repository = new OrderRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    private Order CreateTestOrder(int orderId = 1, string username = "testuser")
    {
        return new Order
        {
            OrderId = orderId,
            Username = username,
            OrderDate = DateTime.UtcNow,
            FirstName = "John",
            LastName = "Doe",
            Address = "123 Main St",
            City = "Springfield",
            State = "IL",
            PostalCode = "62701",
            Country = "USA",
            Phone = "555-1234",
            Email = "john@example.com",
            Total = 29.97m
        };
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsOrder()
    {
        // Arrange
        var order = CreateTestOrder();
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.OrderId);
        Assert.Equal("testuser", result.Username);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task OrderBelongsToUserAsync_WhenOrderBelongsToUser_ReturnsTrue()
    {
        // Arrange
        var order = CreateTestOrder(1, "testuser");
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.OrderBelongsToUserAsync(1, "testuser");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task OrderBelongsToUserAsync_WhenOrderDoesNotBelongToUser_ReturnsFalse()
    {
        // Arrange
        var order = CreateTestOrder(1, "testuser");
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.OrderBelongsToUserAsync(1, "otheruser");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task OrderBelongsToUserAsync_WithInvalidOrderId_ReturnsFalse()
    {
        // Act
        var result = await _repository.OrderBelongsToUserAsync(999, "testuser");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task AddAsync_AddsOrderToDatabase()
    {
        // Arrange
        var order = CreateTestOrder();

        // Act
        await _repository.AddAsync(order);

        // Assert
        Assert.Equal(1, await _context.Orders.CountAsync());
    }

    [Fact]
    public async Task SaveChangesAsync_PersistsChanges()
    {
        // Arrange
        var order = CreateTestOrder();
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Act
        order.Total = 99.99m;
        await _repository.SaveChangesAsync();

        // Assert
        var updated = await _context.Orders.FindAsync(1);
        Assert.NotNull(updated);
        Assert.Equal(99.99m, updated.Total);
    }

    [Fact]
    public async Task GetByIdAsync_IncludesOrderDetails()
    {
        // Arrange
        var genre = new Genre { GenreId = 1, Name = "Rock" };
        var artist = new Artist { ArtistId = 1, Name = "Test Artist" };
        var album = new Album { AlbumId = 1, Title = "Test Album", GenreId = 1, ArtistId = 1, Price = 9.99m };
        _context.Genres.Add(genre);
        _context.Artists.Add(artist);
        _context.Albums.Add(album);
        await _context.SaveChangesAsync();

        var order = CreateTestOrder();
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        _context.OrderDetails.Add(new OrderDetail
        {
            OrderDetailId = 1,
            OrderId = 1,
            AlbumId = 1,
            Quantity = 2,
            UnitPrice = 9.99m
        });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.OrderDetails);
        Assert.Equal(2, result.OrderDetails[0].Quantity);
    }
}
