using ClickAndBliss.Application.DTOs;
using ClickAndBliss.Domain.Interfaces;
using ClickAndBliss.Domain.Entities;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic;

namespace ClickAndBliss.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto> RegisterUserAsync(RegisterUserDto registerDto)
        {
            // Проверяем уникальность email и телефона
            if (await _userRepository.IsEmailUniqueAsync(registerDto.Email) == false)
            {
                throw new InvalidOperationException("Пользователь с таким email уже существует");
            }

            if (!string.IsNullOrEmpty(registerDto.PhoneNumber) && 
                await _userRepository.IsPhoneUniqueAsync(registerDto.PhoneNumber) == false)
            {
                throw new InvalidOperationException("Пользователь с таким телефоном уже существует");
            }

            // Создаем нового пользователя
            var user = new User
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                Phone = registerDto.PhoneNumber,
                PasswordHash = HashPassword(registerDto.Password),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var createdUser = await _userRepository.CreateAsync(user);

            return new UserDto
            {
                Id = createdUser.Id,
                FirstName = createdUser.FirstName,
                LastName = createdUser.LastName,
                Email = createdUser.Email,
                PhoneNumber = createdUser.Phone,
                CreatedAt = createdUser.CreatedAt,
                IsActive = createdUser.IsActive
            };
        }

        public async Task<string> LoginUserAsync(LoginDto loginDto)
        {
            // Проверяем, является ли ввод email или телефоном
            var user = await _userRepository.GetByEmailAsync(loginDto.EmailOrPhone);
            if (user == null)
            {
                // Если не найден по email, пробуем найти по телефону
                user = await _userRepository.GetByPhoneAsync(loginDto.EmailOrPhone);
            }
            
            if (user == null || !VerifyPassword(loginDto.Password, user.PasswordHash))
            {
                return string.Empty; // Возвращаем пустую строку при неудачной авторизации
            }

            // Обновляем время последнего входа
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            // Возвращаем JWT токен или другой идентификатор сессии
            // Здесь можно добавить генерацию JWT токена
            return $"user_{user.Id}_{DateTime.UtcNow.Ticks}";
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.Phone,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive
            };
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.Phone,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive
            };
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                PhoneNumber = u.Phone,
                CreatedAt = u.CreatedAt,
                IsActive = u.IsActive
            });
        }

        public async Task<UserDto> UpdateUserAsync(int id, UserDto userDto)
        {
            var existingUser = await _userRepository.GetByIdAsync(id);
            if (existingUser == null)
            {
                throw new InvalidOperationException("Пользователь не найден");
            }

            // Проверяем уникальность email и телефона для других пользователей
            if (userDto.Email != existingUser.Email && 
                await _userRepository.IsEmailUniqueAsync(userDto.Email) == false)
            {
                throw new InvalidOperationException("Пользователь с таким email уже существует");
            }

            if (!string.IsNullOrEmpty(userDto.PhoneNumber) && 
                userDto.PhoneNumber != existingUser.Phone && 
                await _userRepository.IsPhoneUniqueAsync(userDto.PhoneNumber) == false)
            {
                throw new InvalidOperationException("Пользователь с таким телефоном уже существует");
            }

            existingUser.FirstName = userDto.FirstName;
            existingUser.LastName = userDto.LastName;
            existingUser.Email = userDto.Email;
            existingUser.Phone = userDto.PhoneNumber;
            existingUser.IsActive = userDto.IsActive;

            var updatedUser = await _userRepository.UpdateAsync(existingUser);

            return new UserDto
            {
                Id = updatedUser.Id,
                FirstName = updatedUser.FirstName,
                LastName = updatedUser.LastName,
                Email = updatedUser.Email,
                PhoneNumber = updatedUser.Phone,
                CreatedAt = updatedUser.CreatedAt,
                IsActive = updatedUser.IsActive
            };
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new InvalidOperationException("Пользователь не найден");
            }

            await _userRepository.DeleteAsync(id);
        }

        public async Task<bool> IsEmailUniqueAsync(string email)
        {
            return await _userRepository.IsEmailUniqueAsync(email);
        }

        public async Task<bool> IsPhoneUniqueAsync(string phone)
        {
            return await _userRepository.IsPhoneUniqueAsync(phone);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashedPassword = HashPassword(password);
            return hashedPassword == hash;
        }
    }
}
