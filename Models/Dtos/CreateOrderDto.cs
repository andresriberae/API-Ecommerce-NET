using System;

namespace Ecommerce.Models.Dtos;

public class CreateOrderDto
{
    public List<CreateOrderDetailDto> Products { get; set; } = new();
}
