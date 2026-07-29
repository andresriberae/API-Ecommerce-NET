using System;
using Ecommerce.Models;

namespace Ecommerce.Repository.IRepository;

public interface IOrderRepository
{
    Task<ICollection<Order>> GetOrdersAsync();
    Task<Order?> GetOrderAsync(int orderId);
    Task<ICollection<Order>> GetOrderByUserAsync(string userId);
    Task<bool> OrderExistsAsync(int orderId);

    Task<bool> CreateOrderAsync(Order order);
    bool UpdateOrder(Order order);
    bool DeleteOrder(Order order);
    Task<bool> SaveAsync();

}
