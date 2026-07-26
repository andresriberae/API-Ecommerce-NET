using System;
using Ecommerce.Models;

namespace Ecommerce.Repository.IRepository;

public interface IOrderRepository
{
    ICollection<Order> GetOrders();
    Order? GetOrder(int orderId);
    ICollection<Order> GetOrderByUser(string userId);
    bool OrderExists(int orderId);
    bool CreateOrder(Order order);
    bool UpdateOrder(Order order);
    bool DeleteOrder(Order order);
    bool Save();

}
