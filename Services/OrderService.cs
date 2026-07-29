using System;
using System.Security.Claims;
using AutoMapper;
using Ecommerce.Constants;
using Ecommerce.Models;
using Ecommerce.Models.Dtos;
using Ecommerce.Repository.IRepository;
using Ecommerce.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _db;
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    private readonly IHttpContextAccessor _httpContextAccessor;

    public OrderService(
        ApplicationDbContext db,
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _mapper = mapper;
        _httpContextAccessor = httpContextAccessor;
    }


    public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto)
    {
        if (dto?.Products == null || !dto.Products.Any())
            throw new InvalidOperationException("El pedido debe contener al menos un producto.");

        var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            throw new UnauthorizedAccessException("Usuario no autenticado.");

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var productIds = dto.Products.Select(p => p.ProductId).ToList();

            // Obtener productos desde ProductRepository (o _db directamente)
            var productsList = await _db.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToListAsync();

            var productsFromDb = productsList.ToDictionary(p => p.ProductId);

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                Total = 0,
                Details = new List<OrderDetail>()
            };

            foreach (var item in dto.Products)
            {
                if (!productsFromDb.TryGetValue(item.ProductId, out var product))
                    throw new InvalidOperationException($"El producto {item.ProductId} no existe.");

                if (product.Stock < item.Quantity)
                    throw new InvalidOperationException($"Stock insuficiente para {product.Name}.");

                product.Stock -= item.Quantity;

                order.Details.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                order.Total += product.Price * item.Quantity;
            }

            // 1. Usar el método asíncrono del repositorio para registrar la orden
            await _orderRepository.CreateOrderAsync(order);

            // 2. Guardar todos los cambios (Orden + Descuento de Stock de Productos)
            await _orderRepository.SaveAsync();

            // 3. Confirmar la transacción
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
        var orders = _orderRepository.GetOrdersAsync();
        return Task.FromResult(
            _mapper.Map<ICollection<OrderDto>>(orders));
    }

    public async Task<OrderDto?> GetOrderAsync(int orderId)
    {
        var order = await _orderRepository.GetOrderAsync(orderId);

        if (order == null)
            return null;

        return await Task.FromResult(_mapper.Map<OrderDto>(order));
    }

    public async Task<ICollection<OrderDto>> GetOrdersByUserAsync(string userId)
    {
        var orders = await _orderRepository.GetOrderByUserAsync(userId);
        return _mapper.Map<ICollection<OrderDto>>(orders);
    }

    public async Task<bool> CancelOrderAsync(int orderId)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var order = await _orderRepository.GetOrderAsync(orderId);
            if (order == null)
                return false;
            if (order.Status != OrderStatus.Pending)
                return false;
            foreach (var detail in order.Details)
            {
                var product = _productRepository.GetProduct(detail.ProductId);
                if (product != null)
                {
                    product.Stock += detail.Quantity;
                    _productRepository.UpdateProductForService(product);
                }
            }

            order.Status = OrderStatus.Cancelled;
            _orderRepository.UpdateOrder(order);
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

    public async Task<bool> PayOrderAsync(int orderId)
    {
        var order = await _orderRepository.GetOrderAsync(orderId);
        if (order == null)
            return false;
        if (order.Status != OrderStatus.Pending)
            return false;
        order.Status = OrderStatus.Paid;
        _orderRepository.UpdateOrder(order);
        await _db.SaveChangesAsync();
        return true;
    }
}
