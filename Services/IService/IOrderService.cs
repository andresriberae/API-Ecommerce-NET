using System;
using Ecommerce.Models.Dtos;

namespace Ecommerce.Services.IService;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto);
    Task<ICollection<OrderDto>> GetOrdersAsync();
    Task<OrderDto?> GetOrderAsync(int orderId);
    Task<ICollection<OrderDto>> GetOrdersByUserAsync(string userId);
    Task<bool> CancelOrderAsync(int orderId);
    Task<bool> PayOrderAsync(int orderId);

}
