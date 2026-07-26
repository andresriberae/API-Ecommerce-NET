using System;
using AutoMapper;
using Ecommerce.Models;
using Ecommerce.Models.Dtos;
using Ecommerce.Repository.IRepository;
using Ecommerce.Services.IService;

namespace Ecommerce.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _db;
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public OrderService(
        ApplicationDbContext db,
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IMapper mapper)
    {
        _db = db;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _mapper = mapper;
    }


    public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var order = new Order
            {
                UserId = "USER_ID", // Más adelante lo obtendremos del JWT
                OrderDate = DateTime.UtcNow,
                Total = 0,
                Details = new List<OrderDetail>()
            };
            foreach (var item in dto.Products)
            {
                var product = _productRepository.GetProduct(item.ProductId);

                if (product == null)
                    throw new InvalidOperationException($"El producto {item.ProductId} no existe.");

                if (product.Stock < item.Quantity)
                    throw new InvalidOperationException($"Stock insuficiente para {product.Name}.");

                product.Stock -= item.Quantity;

                _productRepository.UpdateProductForService(product);

                order.Details.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    Product = product
                });

                order.Total += product.Price * item.Quantity;
            }
            _orderRepository.CreateOrder(order);
            await _db.SaveChangesAsync();
            // Aquí irá toda la compra
            await transaction.CommitAsync();
            return _mapper.Map<OrderDto>(order);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public Task<ICollection<OrderDto>> GetOrdersAsync()
    {
        var orders = _orderRepository.GetOrders();
        return Task.FromResult(
            _mapper.Map<ICollection<OrderDto>>(orders));
    }

    public async Task<OrderDto?> GetOrderAsync(int orderId)
    {
        var order = _orderRepository.GetOrder(orderId);

        if (order == null)
            return null;

        return await Task.FromResult(_mapper.Map<OrderDto>(order));
    }

    public async Task<ICollection<OrderDto>> GetOrdersByUserAsync(string userId)
    {
        var orders = _orderRepository.GetOrderByUser(userId);
        return await Task.FromResult(_mapper.Map<ICollection<OrderDto>>(orders));
    }

    public async Task<bool> CancelOrderAsync(int orderId)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var order = _orderRepository.GetOrder(orderId);
            if (order == null)
                return false;
            // devolver stock
            foreach (var detail in order.Details)
            {
                var product = _productRepository.GetProduct(detail.ProductId);
                if (product != null)
                {
                    product.Stock += detail.Quantity;
                    _productRepository.UpdateProductForService(product);
                }
            }
            // eliminar orden
            _orderRepository.DeleteOrder(order);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
