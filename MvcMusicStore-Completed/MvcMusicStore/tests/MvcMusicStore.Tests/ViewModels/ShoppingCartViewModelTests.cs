using MvcMusicStore.Web.ViewModels;
using Xunit;

namespace MvcMusicStore.Tests.ViewModels;

public class ShoppingCartViewModelTests
{
    [Fact]
    public void ShoppingCartViewModel_DefaultConstructor_InitializesProperties()
    {
        // Arrange & Act
        var viewModel = new ShoppingCartViewModel();

        // Assert
        Assert.NotNull(viewModel.CartItems);
        Assert.Empty(viewModel.CartItems);
        Assert.Equal(0m, viewModel.CartTotal);
    }

    [Fact]
    public void ShoppingCartViewModel_SetCartTotal_ReturnsCorrectTotal()
    {
        // Arrange
        var viewModel = new ShoppingCartViewModel();

        // Act
        viewModel.CartTotal = 29.97m;

        // Assert
        Assert.Equal(29.97m, viewModel.CartTotal);
    }

    [Fact]
    public void ShoppingCartViewModel_SetCartItems_ReturnsCorrectItems()
    {
        // Arrange
        var viewModel = new ShoppingCartViewModel();
        var cartItems = new List<MvcMusicStore.Domain.Entities.Cart>
        {
            new MvcMusicStore.Domain.Entities.Cart { RecordId = 1, Count = 2 },
            new MvcMusicStore.Domain.Entities.Cart { RecordId = 2, Count = 1 }
        };

        // Act
        viewModel.CartItems = cartItems;

        // Assert
        Assert.Equal(2, viewModel.CartItems.Count);
    }

    [Fact]
    public void ShoppingCartViewModel_FullPropertySet_AllPropertiesCorrect()
    {
        // Arrange & Act
        var viewModel = new ShoppingCartViewModel
        {
            CartTotal = 49.99m,
            CartItems = new List<MvcMusicStore.Domain.Entities.Cart>
            {
                new MvcMusicStore.Domain.Entities.Cart { RecordId = 1, Count = 3 }
            }
        };

        // Assert
        Assert.Equal(49.99m, viewModel.CartTotal);
        Assert.Single(viewModel.CartItems);
        Assert.Equal(3, viewModel.CartItems[0].Count);
    }
}
