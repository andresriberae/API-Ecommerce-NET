using System;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Models;

public class Order
{
    [Key]
    public int OrderId { get; set; }
    [Required]
    public string UserId { get; set; } = string.Empty;
    [Required]
    public decimal Total { get; set; }
    public DateTime OrderDate { get; set; }
    [Required]
    public ICollection<OrderDetail> Details { get; set; } = new List<OrderDetail>();
}
