using System;
using Ecommerce.Models.Dtos;
using Ecommerce.Models.Dtos.Responses;

namespace Ecommerce.Services.IService;

public interface IAuthService
{
    Task<bool> RegisterAsync(RegisterDto dto);

    Task<LoginResponseDto?> LoginAsync(LoginDto dto);

    Task<ICollection<UserDto>> GetUsersAsync();

    Task<UserDto?> GetUserByIdAsync(string userId);

}
