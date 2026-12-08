using MvcMusicStore.Web.Models;
using Xunit;

namespace MvcMusicStore.Tests.Models;

public class AccountModelsTests
{
    [Fact]
    public void LogOnModel_DefaultConstructor_InitializesProperties()
    {
        // Arrange & Act
        var model = new LogOnModel();

        // Assert
        Assert.Equal(string.Empty, model.UserName);
        Assert.Equal(string.Empty, model.Password);
        Assert.False(model.RememberMe);
    }

    [Fact]
    public void LogOnModel_SetUserName_ReturnsCorrectUserName()
    {
        // Arrange
        var model = new LogOnModel();

        // Act
        model.UserName = "testuser";

        // Assert
        Assert.Equal("testuser", model.UserName);
    }

    [Fact]
    public void LogOnModel_SetPassword_ReturnsCorrectPassword()
    {
        // Arrange
        var model = new LogOnModel();

        // Act
        model.Password = "password123";

        // Assert
        Assert.Equal("password123", model.Password);
    }

    [Fact]
    public void LogOnModel_SetRememberMe_ReturnsCorrectValue()
    {
        // Arrange
        var model = new LogOnModel();

        // Act
        model.RememberMe = true;

        // Assert
        Assert.True(model.RememberMe);
    }

    [Fact]
    public void LogOnModel_FullPropertySet_AllPropertiesCorrect()
    {
        // Arrange & Act
        var model = new LogOnModel
        {
            UserName = "john",
            Password = "secret",
            RememberMe = true
        };

        // Assert
        Assert.Equal("john", model.UserName);
        Assert.Equal("secret", model.Password);
        Assert.True(model.RememberMe);
    }

    [Fact]
    public void RegisterModel_DefaultConstructor_InitializesProperties()
    {
        // Arrange & Act
        var model = new RegisterModel();

        // Assert
        Assert.Equal(string.Empty, model.UserName);
        Assert.Equal(string.Empty, model.Email);
        Assert.Equal(string.Empty, model.Password);
        Assert.Equal(string.Empty, model.ConfirmPassword);
    }

    [Fact]
    public void RegisterModel_SetAllProperties_ReturnsCorrectValues()
    {
        // Arrange & Act
        var model = new RegisterModel
        {
            UserName = "newuser",
            Email = "newuser@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!"
        };

        // Assert
        Assert.Equal("newuser", model.UserName);
        Assert.Equal("newuser@example.com", model.Email);
        Assert.Equal("Password123!", model.Password);
        Assert.Equal("Password123!", model.ConfirmPassword);
    }

    [Fact]
    public void ChangePasswordModel_DefaultConstructor_InitializesProperties()
    {
        // Arrange & Act
        var model = new ChangePasswordModel();

        // Assert
        Assert.Equal(string.Empty, model.OldPassword);
        Assert.Equal(string.Empty, model.NewPassword);
        Assert.Equal(string.Empty, model.ConfirmPassword);
    }

    [Fact]
    public void ChangePasswordModel_SetAllProperties_ReturnsCorrectValues()
    {
        // Arrange & Act
        var model = new ChangePasswordModel
        {
            OldPassword = "OldPass123!",
            NewPassword = "NewPass456!",
            ConfirmPassword = "NewPass456!"
        };

        // Assert
        Assert.Equal("OldPass123!", model.OldPassword);
        Assert.Equal("NewPass456!", model.NewPassword);
        Assert.Equal("NewPass456!", model.ConfirmPassword);
    }

    [Fact]
    public void RegisterModel_PasswordAndConfirmPasswordMatch_AreEqual()
    {
        // Arrange & Act
        var model = new RegisterModel
        {
            Password = "TestPass123!",
            ConfirmPassword = "TestPass123!"
        };

        // Assert
        Assert.Equal(model.Password, model.ConfirmPassword);
    }

    [Fact]
    public void ChangePasswordModel_NewPasswordAndConfirmPasswordMatch_AreEqual()
    {
        // Arrange & Act
        var model = new ChangePasswordModel
        {
            NewPassword = "NewPass789!",
            ConfirmPassword = "NewPass789!"
        };

        // Assert
        Assert.Equal(model.NewPassword, model.ConfirmPassword);
    }
}
