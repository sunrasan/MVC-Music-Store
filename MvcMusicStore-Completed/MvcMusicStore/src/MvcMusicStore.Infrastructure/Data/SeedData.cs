using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Infrastructure.Data;

namespace MvcMusicStore.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(MusicStoreDbContext context)
    {
        if (await context.Genres.AnyAsync())
            return;

        var genres = new List<Genre>
        {
            new Genre { Name = "Rock" },
            new Genre { Name = "Jazz" },
            new Genre { Name = "Metal" },
            new Genre { Name = "Alternative" },
            new Genre { Name = "Disco" },
            new Genre { Name = "Blues" },
            new Genre { Name = "Latin" },
            new Genre { Name = "Reggae" },
            new Genre { Name = "Pop" },
            new Genre { Name = "Classical" }
        };

        await context.Genres.AddRangeAsync(genres);
        await context.SaveChangesAsync();

        var artists = new List<Artist>
        {
            new Artist { Name = "AC/DC" },
            new Artist { Name = "Accept" },
            new Artist { Name = "Aerosmith" },
            new Artist { Name = "Alanis Morissette" },
            new Artist { Name = "Alice In Chains" },
            new Artist { Name = "Amy Winehouse" },
            new Artist { Name = "Audioslave" },
            new Artist { Name = "Black Sabbath" },
            new Artist { Name = "Deep Purple" },
            new Artist { Name = "Foo Fighters" },
            new Artist { Name = "Guns N' Roses" },
            new Artist { Name = "Iron Maiden" },
            new Artist { Name = "Led Zeppelin" },
            new Artist { Name = "Metallica" },
            new Artist { Name = "Nirvana" },
            new Artist { Name = "Ozzy Osbourne" },
            new Artist { Name = "Pearl Jam" },
            new Artist { Name = "Pink Floyd" },
            new Artist { Name = "Queen" },
            new Artist { Name = "Red Hot Chili Peppers" },
            new Artist { Name = "Santana" },
            new Artist { Name = "Soundgarden" },
            new Artist { Name = "The Rolling Stones" },
            new Artist { Name = "U2" },
            new Artist { Name = "Van Halen" }
        };

        await context.Artists.AddRangeAsync(artists);
        await context.SaveChangesAsync();

        var rock = genres.First(g => g.Name == "Rock");
        var metal = genres.First(g => g.Name == "Metal");
        var alternative = genres.First(g => g.Name == "Alternative");
        var pop = genres.First(g => g.Name == "Pop");

        var albums = new List<Album>
        {
            new Album { Title = "For Those About To Rock We Salute You", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "AC/DC"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Let There Be Rock", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "AC/DC"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Balls to the Wall", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Accept"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Big Ones", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Aerosmith"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Jagged Little Pill", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Alanis Morissette"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Facelift", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Alice In Chains"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Frank", Genre = pop, Price = 8.99M, Artist = artists.First(a => a.Name == "Amy Winehouse"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Revelations", Genre = alternative, Price = 8.99M, Artist = artists.First(a => a.Name == "Audioslave"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Black Sabbath Vol. 4 (Remaster)", Genre = metal, Price = 8.99M, Artist = artists.First(a => a.Name == "Black Sabbath"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Machine Head", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Deep Purple"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "In Your Honor [Disc 1]", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Foo Fighters"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Appetite for Destruction", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Guns N' Roses"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "The Number of The Beast", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Iron Maiden"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Led Zeppelin IV", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Led Zeppelin"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Master Of Puppets", Genre = metal, Price = 8.99M, Artist = artists.First(a => a.Name == "Metallica"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Nevermind", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Nirvana"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Blizzard of Ozz", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Ozzy Osbourne"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Ten", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Pearl Jam"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Dark Side Of The Moon", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Pink Floyd"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Greatest Hits I", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Queen"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Californication", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Red Hot Chili Peppers"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Supernatural", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Santana"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "A-Sides", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Soundgarden"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Hot Rocks, 1964-1971 (Disc 1)", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "The Rolling Stones"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Achtung Baby", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "U2"), AlbumArtUrl = "/images/placeholder.gif" },
            new Album { Title = "Van Halen", Genre = rock, Price = 8.99M, Artist = artists.First(a => a.Name == "Van Halen"), AlbumArtUrl = "/images/placeholder.gif" }
        };

        await context.Albums.AddRangeAsync(albums);
        await context.SaveChangesAsync();
    }
}
