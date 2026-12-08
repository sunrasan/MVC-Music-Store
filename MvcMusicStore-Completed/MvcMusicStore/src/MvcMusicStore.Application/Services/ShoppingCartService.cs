using MvcMusicStore.Application.Interfaces;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;

namespace MvcMusicStore.Application.Services;

public class ShoppingCartService : IShoppingCartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IAlbumRepository _albumRepository;
    private readonly IOrderRepository _orderRepository;

    public ShoppingCartService(
        ICartRepository cartRepository,
        IAlbumRepository albumRepository,
        IOrderRepository orderRepository)
    {
        _cartRepository = cartRepository;
        _albumRepository = albumRepository;
        _orderRepository = orderRepository;
    }

    public async Task<List<Cart>> GetCartItemsAsync(string cartId)
    {
        return await _cartRepository.GetCartItemsAsync(cartId);
    }

    public async Task AddToCartAsync(string cartId, int albumId)
    {
        var cartItem = await _cartRepository.GetCartItemAsync(cartId, albumId);

        if (cartItem == null)
        {
            cartItem = new Cart
            {
                AlbumId = albumId,
                CartId = cartId,
                Count = 1,
                DateCreated = DateTime.UtcNow
            };
            await _cartRepository.AddCartItemAsync(cartItem);
        }
        else
        {
            cartItem.Count++;
            await _cartRepository.SaveChangesAsync();
        }
    }

    public async Task<int> RemoveFromCartAsync(string cartId, int recordId)
    {
        var cartItem = await _cartRepository.GetCartItemByRecordIdAsync(cartId, recordId);

        int itemCount = 0;

        if (cartItem != null)
        {
            if (cartItem.Count > 1)
            {
                cartItem.Count--;
                itemCount = cartItem.Count;
                await _cartRepository.SaveChangesAsync();
            }
            else
            {
                await _cartRepository.RemoveCartItemAsync(cartItem);
            }
        }

        return itemCount;
    }

    public async Task EmptyCartAsync(string cartId)
    {
        var cartItems = await _cartRepository.GetCartsByCartIdAsync(cartId);
        foreach (var item in cartItems)
        {
            await _cartRepository.RemoveCartItemAsync(item);
        }
    }

    public async Task<int> GetCartCountAsync(string cartId)
    {
        var items = await _cartRepository.GetCartItemsAsync(cartId);
        return items.Sum(i => i.Count);
    }

    public async Task<decimal> GetCartTotalAsync(string cartId)
    {
        var items = await _cartRepository.GetCartItemsAsync(cartId);
        return items.Sum(i => i.Count * (i.Album?.Price ?? 0));
    }

    public async Task<int> CreateOrderAsync(string cartId, Order order)
    {
        decimal orderTotal = 0;
        var cartItems = await GetCartItemsAsync(cartId);

        // Save the order first to get the OrderId
        await _orderRepository.AddAsync(order);

        foreach (var item in cartItems)
        {
            var orderDetail = new OrderDetail
            {
                AlbumId = item.AlbumId,
                OrderId = order.OrderId,
                UnitPrice = item.Album?.Price ?? 0,
                Quantity = item.Count
            };

            orderTotal += item.Count * (item.Album?.Price ?? 0);
            order.OrderDetails.Add(orderDetail);
        }

        order.Total = orderTotal;
        await _orderRepository.SaveChangesAsync();
        await EmptyCartAsync(cartId);

        return order.OrderId;
    }

    public async Task MigrateCartAsync(string oldCartId, string newCartId)
    {
        var cartItems = await _cartRepository.GetCartsByCartIdAsync(oldCartId);
        foreach (var item in cartItems)
        {
            item.CartId = newCartId;
        }
        await _cartRepository.SaveChangesAsync();
    }
}
