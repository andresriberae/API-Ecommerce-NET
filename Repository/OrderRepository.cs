using System;
using Ecommerce.Models;
using Ecommerce.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Repository;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _db;

    public OrderRepository(ApplicationDbContext dbContext)
    {
        _db = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<ICollection<Order>> GetOrdersAsync()
    {
        return await _db.Orders
            .AsNoTracking() // Optimizacion: no rastrea entidades en memoria para lecturas
            .Include(o => o.Details)
            .ThenInclude(d => d.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderAsync(int orderId)
    {
        if (orderId <= 0)
        {
            return null;
        }
        return await _db.Orders
            .AsNoTracking()
            .Include(o => o.Details)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);
    }

    public async Task<ICollection<Order>> GetOrderByUserAsync(string userId)
    {
        return await _db.Orders
           .AsNoTracking()
           .Include(o => o.Details)
               .ThenInclude(d => d.Product)
           .Where(o => o.UserId == userId)
           .OrderByDescending(o => o.OrderDate)
           .ToListAsync();
    }

    public async Task<bool> OrderExistsAsync(int orderId)
    {
        if (orderId <= 0) return false;
        return await _db.Orders.AnyAsync(o => o.OrderId == orderId);
    }

    public async Task<bool> CreateOrderAsync(Order order)
    {
        if (order == null) return false;
        await _db.Orders.AddAsync(order);
        return true;
    }

    public bool UpdateOrder(Order order)
    {
        if(order == null) return false;
        _db.Orders.Update(order);
        return true;
    }

    public bool DeleteOrder(Order order)
    {
        if(order == null) return false;
        _db.Orders.Remove(order);
        return true;
    }

    public async Task<bool> SaveAsync()
    {
        return await _db.SaveChangesAsync() > 0;
    }
}
