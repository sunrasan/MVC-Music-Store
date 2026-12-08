using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;
using MvcMusicStore.Infrastructure.Data;

namespace MvcMusicStore.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly MusicStoreDbContext _context;

    public CartRepository(MusicStoreDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cart>> GetCartItemsAsync(string cartId)
    {
        return await _context.Carts
            .Include(c => c.Album)
            .Where(c => c.CartId == cartId)
            .ToListAsync();
    }

    public async Task<Cart?> GetCartItemAsync(string cartId, int albumId)
    {
        return await _context.Carts
            .SingleOrDefaultAsync(c => c.CartId == cartId && c.AlbumId == albumId);
    }

    public async Task<Cart?> GetCartItemByRecordIdAsync(string cartId, int recordId)
    {
        return await _context.Carts
            .SingleOrDefaultAsync(c => c.CartId == cartId && c.RecordId == recordId);
    }

    public async Task AddCartItemAsync(Cart cartItem)
    {
        _context.Carts.Add(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task RemoveCartItemAsync(Cart cartItem)
    {
        _context.Carts.Remove(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Cart>> GetCartsByCartIdAsync(string cartId)
    {
        return await _context.Carts
            .Where(c => c.CartId == cartId)
            .ToListAsync();
    }

    public async Task<Cart?> GetCartByRecordIdAsync(int recordId)
    {
        return await _context.Carts
            .Include(c => c.Album)
            .FirstOrDefaultAsync(c => c.RecordId == recordId);
    }
}
