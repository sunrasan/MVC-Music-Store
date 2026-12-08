using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Domain.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
    Task<bool> OrderBelongsToUserAsync(int orderId, string username);
    Task AddAsync(Order order);
    Task SaveChangesAsync();
}
