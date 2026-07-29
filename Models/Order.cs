using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Ecommerce.Constants;

namespace Ecommerce.Models;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    // Dirección de entrega congelada en la orden
    public int? ShippingAddressId { get; set; }

    [ForeignKey(nameof(ShippingAddressId))]
    public virtual Address? ShippingAddress { get; set; }

    // ID devuelto por la pasarela de pagos (Stripe, PayPal, etc.)
    public string? PaymentTransactionId { get; set; }
    
    [Required]
    public ICollection<OrderDetail> Details { get; set; } = new List<OrderDetail>();
}
