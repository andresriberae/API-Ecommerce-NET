using System;
using Ecommerce.Constants;

namespace Ecommerce.Models.Dtos;

public class OrderDto
{

    public int OrderId { get; set; }

    public string UserId { get; set; }

    public decimal Total { get; set; }

    public DateTime OrderDate { get; set; }

    public OrderStatus Status { get; set; }

    public List<OrderDetailDto> Details { get; set; } = new();
}
