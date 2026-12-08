using MvcMusicStore.Domain.Entities;
using Xunit;

namespace MvcMusicStore.Tests.Domain;

public class ArtistEntityTests
{
    [Fact]
    public void Artist_DefaultConstructor_InitializesProperties()
    {
        // Arrange & Act
        var artist = new Artist();

        // Assert
        Assert.Equal(0, artist.ArtistId);
        Assert.Equal(string.Empty, artist.Name);
    }

    [Fact]
    public void Artist_SetName_ReturnsCorrectName()
    {
        // Arrange
        var artist = new Artist();

        // Act
        artist.Name = "The Beatles";

        // Assert
        Assert.Equal("The Beatles", artist.Name);
    }

    [Fact]
    public void Artist_SetArtistId_ReturnsCorrectId()
    {
        // Arrange
        var artist = new Artist();

        // Act
        artist.ArtistId = 42;

        // Assert
        Assert.Equal(42, artist.ArtistId);
    }

    [Fact]
    public void Artist_FullPropertySet_AllPropertiesCorrect()
    {
        // Arrange & Act
        var artist = new Artist
        {
            ArtistId = 7,
            Name = "Led Zeppelin"
        };

        // Assert
        Assert.Equal(7, artist.ArtistId);
        Assert.Equal("Led Zeppelin", artist.Name);
    }

    [Fact]
    public void Artist_EmptyName_IsAllowed()
    {
        // Arrange & Act
        var artist = new Artist { Name = string.Empty };

        // Assert
        Assert.Equal(string.Empty, artist.Name);
    }
}
