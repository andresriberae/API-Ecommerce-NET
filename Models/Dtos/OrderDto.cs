using System;

namespace Ecommerce.Models.Dtos;

public class OrderDto
{

    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public DateTime OrderDate { get; set; }

    public List<OrderDetailDto> Details { get; set; } = new();
}
