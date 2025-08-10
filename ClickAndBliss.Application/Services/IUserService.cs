using ClickAndBliss.Application.DTOs;

namespace ClickAndBliss.Application.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<UserDto> RegisterUserAsync(RegisterUserDto registerUserDto);
    Task<string> LoginUserAsync(LoginDto loginDto);
    Task<UserDto> UpdateUserAsync(int id, UserDto updateUserDto);
    Task DeleteUserAsync(int id);
    Task<bool> IsEmailUniqueAsync(string email);
    Task<bool> IsPhoneUniqueAsync(string phoneNumber);
    
    // Добавляем недостающий метод
    Task<UserDto?> GetUserByEmailAsync(string email);
}
