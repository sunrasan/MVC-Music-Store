using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Domain.Entities;
using MvcMusicStore.Domain.Interfaces;
using MvcMusicStore.Infrastructure.Data;

namespace MvcMusicStore.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly MusicStoreDbContext _context;

    public OrderRepository(MusicStoreDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.OrderDetails)
            .FirstOrDefaultAsync(o => o.OrderId == id);
    }

    public async Task<bool> OrderBelongsToUserAsync(int orderId, string username)
    {
        return await _context.Orders
            .AnyAsync(o => o.OrderId == orderId && o.Username == username);
    }

    public async Task AddAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
