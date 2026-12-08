using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Application.Interfaces;

public interface IOrderService
{
    Task<Order?> GetOrderByIdAsync(int id);
    Task<bool> OrderBelongsToUserAsync(int orderId, string username);
}
