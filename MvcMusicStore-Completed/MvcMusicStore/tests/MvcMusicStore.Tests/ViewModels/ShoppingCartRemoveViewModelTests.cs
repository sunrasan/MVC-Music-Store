using MvcMusicStore.Web.ViewModels;
using Xunit;

namespace MvcMusicStore.Tests.ViewModels;

public class ShoppingCartRemoveViewModelTests
{
    [Fact]
    public void ShoppingCartRemoveViewModel_DefaultConstructor_InitializesProperties()
    {
        // Arrange & Act
        var viewModel = new ShoppingCartRemoveViewModel();

        // Assert
        Assert.Equal(string.Empty, viewModel.Message);
        Assert.Equal(0m, viewModel.CartTotal);
        Assert.Equal(0, viewModel.CartCount);
        Assert.Equal(0, viewModel.ItemCount);
        Assert.Equal(0, viewModel.DeleteId);
    }

    [Fact]
    public void ShoppingCartRemoveViewModel_SetMessage_ReturnsCorrectMessage()
    {
        // Arrange
        var viewModel = new ShoppingCartRemoveViewModel();

        // Act
        viewModel.Message = "Item removed successfully.";

        // Assert
        Assert.Equal("Item removed successfully.", viewModel.Message);
    }

    [Fact]
    public void ShoppingCartRemoveViewModel_SetCartTotal_ReturnsCorrectTotal()
    {
        // Arrange
        var viewModel = new ShoppingCartRemoveViewModel();

        // Act
        viewModel.CartTotal = 19.98m;

        // Assert
        Assert.Equal(19.98m, viewModel.CartTotal);
    }

    [Fact]
    public void ShoppingCartRemoveViewModel_SetCartCount_ReturnsCorrectCount()
    {
        // Arrange
        var viewModel = new ShoppingCartRemoveViewModel();

        // Act
        viewModel.CartCount = 3;

        // Assert
        Assert.Equal(3, viewModel.CartCount);
    }

    [Fact]
    public void ShoppingCartRemoveViewModel_SetItemCount_ReturnsCorrectItemCount()
    {
        // Arrange
        var viewModel = new ShoppingCartRemoveViewModel();

        // Act
        viewModel.ItemCount = 2;

        // Assert
        Assert.Equal(2, viewModel.ItemCount);
    }

    [Fact]
    public void ShoppingCartRemoveViewModel_SetDeleteId_ReturnsCorrectDeleteId()
    {
        // Arrange
        var viewModel = new ShoppingCartRemoveViewModel();

        // Act
        viewModel.DeleteId = 5;

        // Assert
        Assert.Equal(5, viewModel.DeleteId);
    }

    [Fact]
    public void ShoppingCartRemoveViewModel_FullPropertySet_AllPropertiesCorrect()
    {
        // Arrange & Act
        var viewModel = new ShoppingCartRemoveViewModel
        {
            Message = "Item has been removed from your shopping cart.",
            CartTotal = 29.97m,
            CartCount = 3,
            ItemCount = 1,
            DeleteId = 7
        };

        // Assert
        Assert.Equal("Item has been removed from your shopping cart.", viewModel.Message);
        Assert.Equal(29.97m, viewModel.CartTotal);
        Assert.Equal(3, viewModel.CartCount);
        Assert.Equal(1, viewModel.ItemCount);
        Assert.Equal(7, viewModel.DeleteId);
    }
}
