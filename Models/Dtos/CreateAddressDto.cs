using System;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Models.Dtos;

public class CreateAddressDto
{

    [Required]
    [StringLength(50)]
    public string Label { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string StreetAddress { get; set; } = string.Empty;

    [StringLength(150)]
    public string Reference { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string State { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Country { get; set; } = string.Empty;
}
