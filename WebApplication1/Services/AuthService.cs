using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly AppDbContext _db;   

        public AuthService(IUserRepository userRepository, AppDbContext db)  // 👈 ДОБАВИЛИ
        {
            _userRepository = userRepository;
            _db = db;
        }

        public async Task<(bool IsSuccess, string ErrorMessage)> RegisterAsync(string email, string password)
        {
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return (false, "Неверный формат email");

            if (!Regex.IsMatch(password, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$"))
                return (false, "Пароль должен быть от 6 символов и содержать буквы и цифры");

            var existingUser = await _userRepository.GetByEmailAsync(email);
            if (existingUser != null)
                return (false, "Пользователь с таким email уже существует");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new User
            {
                Name = email,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(newUser);
            await _userRepository.SaveChangesAsync();

            return (true, "Успешная регистрация");
        }

        public async Task<(bool IsSuccess, string ErrorMessage, User? User)> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null)
                return (false, "Пользователь не найден", null);

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return (false, "Неверный пароль", null);

            return (true, "", user);
        }

        // генерация токена
        public async Task<string?> GeneratePasswordResetTokenAsync(string email)
        {
            // 1. Проверяем, есть ли пользователь (но не сообщаем об этом UI)
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
                return null;

            // 2. Удаляем старые токены этого пользователя (гигиена БД)
            var oldTokens = await _db.PasswordResetTokens
                .Where(t => t.UserEmail == email)
                .ToListAsync();
            if (oldTokens.Any())
            {
                _db.PasswordResetTokens.RemoveRange(oldTokens);
            }

            // 3. Генерируем новый токен
            var token = Guid.NewGuid().ToString("N"); // 32-символьная строка без дефисов

            // 4. Сохраняем в БД
            _db.PasswordResetTokens.Add(new PasswordResetToken
            {
                Token = token,
                UserEmail = email,
                ExpiryDate = DateTime.UtcNow.AddHours(1)
            });

            await _db.SaveChangesAsync();

            return token;
        }

        // сброс пароля 
        public async Task<(bool IsSuccess, string ErrorMessage)> ResetPasswordAsync(string token, string newPassword)
        {
            // 1. Валидация нового пароля (тот же Regex)
            if (!Regex.IsMatch(newPassword, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$"))
                return (false, "Пароль должен быть от 6 символов и содержать буквы и цифры");

            // 2. Ищем токен
            var resetToken = await _db.PasswordResetTokens
                .FirstOrDefaultAsync(t => t.Token == token);

            if (resetToken == null)
                return (false, "Ссылка недействительна");

            if (resetToken.IsExpired)
            {
                _db.PasswordResetTokens.Remove(resetToken);
                await _db.SaveChangesAsync();
                return (false, "Срок действия ссылки истёк");
            }

            // 3. Находим пользователя
            var user = await _userRepository.GetByEmailAsync(resetToken.UserEmail);
            if (user == null)
                return (false, "Пользователь не найден");

            // 4. Хэшируем новый пароль и обновляем
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            // 5. Удаляем токен (одноразовость)
            _db.PasswordResetTokens.Remove(resetToken);
            await _db.SaveChangesAsync();

            return (true, "Пароль успешно изменён");
        }
    }
}