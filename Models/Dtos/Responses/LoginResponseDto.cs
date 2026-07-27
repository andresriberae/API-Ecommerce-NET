using System;

namespace Ecommerce.Models.Dtos.Responses;

public class LoginResponseDto
{
    public string Email { get; set; } = string.Empty;

    public string Token { get; set; } = string.Empty;

    public IList<string> Roles { get; set; } = new List<string>();
}
