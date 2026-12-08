using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Infrastructure.Data;

public class MusicStoreDbContext : IdentityDbContext<ApplicationUser>
{
    public MusicStoreDbContext(DbContextOptions<MusicStoreDbContext> options)
        : base(options)
    {
    }

    public DbSet<Album> Albums { get; set; } = null!;
    public DbSet<Genre> Genres { get; set; } = null!;
    public DbSet<Artist> Artists { get; set; } = null!;
    public DbSet<Cart> Carts { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderDetail> OrderDetails { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Set default schema to "public" for PostgreSQL
        modelBuilder.HasDefaultSchema("public");

        // Configure PostgreSQL extensions
        modelBuilder.HasPostgresExtension("uuid-ossp");

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.AlbumId);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(160);
            // Use "numeric" type for PostgreSQL decimal columns
            entity.Property(e => e.Price).HasColumnType("numeric(18,2)");
            entity.Property(e => e.AlbumArtUrl).HasMaxLength(1024);
            entity.HasOne(e => e.Genre)
                  .WithMany(g => g.Albums)
                  .HasForeignKey(e => e.GenreId);
            entity.HasOne(e => e.Artist)
                  .WithMany()
                  .HasForeignKey(e => e.ArtistId);
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.GenreId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(120);
        });

        modelBuilder.Entity<Artist>(entity =>
        {
            entity.HasKey(e => e.ArtistId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(120);
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(e => e.RecordId);
            entity.Property(e => e.CartId).IsRequired().HasMaxLength(50);
            // Map DateTime to timestamptz for PostgreSQL
            entity.Property(e => e.DateCreated).HasColumnType("timestamptz");
            entity.HasOne(e => e.Album)
                  .WithMany()
                  .HasForeignKey(e => e.AlbumId);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId);
            // Use "numeric" type for PostgreSQL decimal columns
            entity.Property(e => e.Total).HasColumnType("numeric(18,2)");
            // Map DateTime to timestamptz for PostgreSQL
            entity.Property(e => e.OrderDate).HasColumnType("timestamptz");
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(e => e.OrderDetailId);
            // Use "numeric" type for PostgreSQL decimal columns
            entity.Property(e => e.UnitPrice).HasColumnType("numeric(18,2)");
            entity.HasOne(e => e.Album)
                  .WithMany(a => a.OrderDetails)
                  .HasForeignKey(e => e.AlbumId);
            entity.HasOne(e => e.Order)
                  .WithMany(o => o.OrderDetails)
                  .HasForeignKey(e => e.OrderId);
        });
    }
}
