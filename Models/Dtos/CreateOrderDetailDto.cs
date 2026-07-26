using System;

namespace Ecommerce.Models.Dtos;

public class CreateOrderDetailDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
