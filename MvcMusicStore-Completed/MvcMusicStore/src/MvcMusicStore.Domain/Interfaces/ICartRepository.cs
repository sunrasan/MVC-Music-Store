using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Domain.Interfaces;

public interface ICartRepository
{
    Task<List<Cart>> GetCartItemsAsync(string cartId);
    Task<Cart?> GetCartItemAsync(string cartId, int albumId);
    Task<Cart?> GetCartItemByRecordIdAsync(string cartId, int recordId);
    Task AddCartItemAsync(Cart cartItem);
    Task SaveChangesAsync();
    Task RemoveCartItemAsync(Cart cartItem);
    Task<IEnumerable<Cart>> GetCartsByCartIdAsync(string cartId);
    Task<Cart?> GetCartByRecordIdAsync(int recordId);
}
