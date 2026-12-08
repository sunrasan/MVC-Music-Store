using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Application.Interfaces;

public interface IShoppingCartService
{
    Task<List<Cart>> GetCartItemsAsync(string cartId);
    Task AddToCartAsync(string cartId, int albumId);
    Task<int> RemoveFromCartAsync(string cartId, int recordId);
    Task EmptyCartAsync(string cartId);
    Task<int> GetCartCountAsync(string cartId);
    Task<decimal> GetCartTotalAsync(string cartId);
    Task<int> CreateOrderAsync(string cartId, Order order);
    Task MigrateCartAsync(string oldCartId, string newCartId);
}
