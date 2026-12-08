using MvcMusicStore.Domain.Entities;
using Xunit;

namespace MvcMusicStore.Tests.Domain;

public class OrderEntityTests
{
    [Fact]
    public void Order_DefaultConstructor_InitializesProperties()
    {
        // Arrange & Act
        var order = new Order();

        // Assert
        Assert.Equal(0, order.OrderId);
        Assert.Equal(string.Empty, order.Username);
        Assert.Equal(string.Empty, order.FirstName);
        Assert.Equal(string.Empty, order.LastName);
        Assert.Equal(string.Empty, order.Address);
        Assert.Equal(string.Empty, order.City);
        Assert.Equal(string.Empty, order.State);
        Assert.Equal(string.Empty, order.PostalCode);
        Assert.Equal(string.Empty, order.Country);
        Assert.Equal(string.Empty, order.Phone);
        Assert.Equal(string.Empty, order.Email);
        Assert.Equal(0m, order.Total);
        Assert.NotNull(order.OrderDetails);
        Assert.Empty(order.OrderDetails);
    }

    [Fact]
    public void Order_SetAllProperties_ReturnsCorrectValues()
    {
        // Arrange & Act
        var order = new Order
        {
            OrderId = 1,
            OrderDate = new DateTime(2024, 1, 15),
            Username = "testuser",
            FirstName = "John",
            LastName = "Doe",
            Address = "123 Main St",
            City = "Springfield",
            State = "IL",
            PostalCode = "62701",
            Country = "USA",
            Phone = "555-1234",
            Email = "john.doe@example.com",
            Total = 29.97m
        };

        // Assert
        Assert.Equal(1, order.OrderId);
        Assert.Equal(new DateTime(2024, 1, 15), order.OrderDate);
        Assert.Equal("testuser", order.Username);
        Assert.Equal("John", order.FirstName);
        Assert.Equal("Doe", order.LastName);
        Assert.Equal("123 Main St", order.Address);
        Assert.Equal("Springfield", order.City);
        Assert.Equal("IL", order.State);
        Assert.Equal("62701", order.PostalCode);
        Assert.Equal("USA", order.Country);
        Assert.Equal("555-1234", order.Phone);
        Assert.Equal("john.doe@example.com", order.Email);
        Assert.Equal(29.97m, order.Total);
    }

    [Fact]
    public void Order_AddOrderDetails_OrderDetailsListUpdated()
    {
        // Arrange
        var order = new Order { OrderId = 1 };
        var detail = new OrderDetail { OrderDetailId = 1, OrderId = 1, AlbumId = 1, Quantity = 2, UnitPrice = 9.99m };

        // Act
        order.OrderDetails.Add(detail);

        // Assert
        Assert.Single(order.OrderDetails);
        Assert.Equal(2, order.OrderDetails[0].Quantity);
    }

    [Fact]
    public void Order_MultipleOrderDetails_AllAdded()
    {
        // Arrange
        var order = new Order { OrderId = 1 };

        // Act
        order.OrderDetails.Add(new OrderDetail { OrderDetailId = 1, Quantity = 1, UnitPrice = 9.99m });
        order.OrderDetails.Add(new OrderDetail { OrderDetailId = 2, Quantity = 2, UnitPrice = 14.99m });

        // Assert
        Assert.Equal(2, order.OrderDetails.Count);
    }

    [Fact]
    public void Order_TotalDecimalPrecision_IsCorrect()
    {
        // Arrange & Act
        var order = new Order { Total = 99.99m };

        // Assert
        Assert.Equal(99.99m, order.Total);
    }
}
