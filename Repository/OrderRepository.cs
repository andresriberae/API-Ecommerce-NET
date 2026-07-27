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
        _db = dbContext;
    }

    public ICollection<Order> GetOrders()
    {
        return _db.Orders
            .Include(o => o.Details)
            .ThenInclude(d => d.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToList();
    }

    public Order? GetOrder(int orderId)
    {
        if (orderId <= 0)
        {
            return null;
        }
        return _db.Orders
            .Include(o => o.Details)
            .ThenInclude(d => d.Product)
            .FirstOrDefault(o => o.OrderId == orderId);
    }

    public ICollection<Order> GetOrderByUser(string userId)
    {
         return _db.Orders
            .Include(o => o.Details)
            .ThenInclude(d => d.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToList();
    }

    public bool OrderExists(int orderId)
    {
        return _db.Orders.Any(o => o.OrderId == orderId);
    }

    public bool CreateOrder(Order order)
    {
        _db.Orders.Add(order);
        return true;
    }

    public bool UpdateOrder(Order order)
    {
        _db.Orders.Update(order);
        return true;
    }

    public bool DeleteOrder(Order order)
    {
        _db.Orders.Remove(order);
        return Save();
    }

    public bool Save()
    {
        return _db.SaveChanges() >= 0;
    }
}
