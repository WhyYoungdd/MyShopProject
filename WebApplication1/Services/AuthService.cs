using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repositories;
using WebApplication1.Validators;

namespace WebApplication1.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly AppDbContext _db;
        private readonly RegisterValidator _registerValidator;

        public AuthService(
            IUserRepository userRepository,
            AppDbContext db,
            RegisterValidator registerValidator)
        {
            _userRepository = userRepository;
            _db = db;
            _registerValidator = registerValidator;
        }

        // =========================
        // РЕГИСТРАЦИЯ
        // =========================
        public async Task<(bool IsSuccess, string ErrorMessage)> RegisterAsync(string email, string password)
        {
            // 1. Валидация через классы
            var validation = _registerValidator.Validate(email, password);
            if (!validation.IsValid)
            {
                return (false, string.Join("; ", validation.Errors));
            }

            // 2. Проверка существования
            var existingUser = await _userRepository.GetByEmailAsync(email);
            if (existingUser != null)
                return (false, "Пользователь с таким email уже существует");

            // 3. Хэширование
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new User
            {
                Name = email,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow,
                Role = "Customer"
            };

            // 4. Сохранение
            await _userRepository.AddAsync(newUser);
            await _userRepository.SaveChangesAsync();

            return (true, "Успешная регистрация");
        }

        // =========================
        // ВХОД
        // =========================
        public async Task<(bool IsSuccess, string ErrorMessage, User? User)> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null)
                return (false, "Пользователь не найден", null);

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return (false, "Неверный пароль", null);

            return (true, "", user);
        }

        // =========================
        // ГЕНЕРАЦИЯ ТОКЕНА СБРОСА ПАРОЛЯ
        // =========================
        public async Task<string?> GeneratePasswordResetTokenAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
                return null;

            // Удаляем старые токены
            var oldTokens = await _db.PasswordResetTokens
                .Where(t => t.UserEmail == email)
                .ToListAsync();

            if (oldTokens.Any())
            {
                _db.PasswordResetTokens.RemoveRange(oldTokens);
            }

            // Новый токен
            var token = Guid.NewGuid().ToString("N");

            _db.PasswordResetTokens.Add(new PasswordResetToken
            {
                Token = token,
                UserEmail = email,
                ExpiryDate = DateTime.UtcNow.AddHours(1)
            });

            await _db.SaveChangesAsync();

            return token;
        }

        // =========================
        // СБРОС ПАРОЛЯ
        // =========================
        public async Task<(bool IsSuccess, string ErrorMessage)> ResetPasswordAsync(string token, string newPassword)
        {
            // 1. Валидация через PasswordValidationRule (наше имя!)
            var passwordValidator = new PasswordValidationRule();
            var validation = passwordValidator.Validate(newPassword);
            if (!validation.IsValid)
            {
                return (false, string.Join("; ", validation.Errors));
            }

            // 2. Поиск токена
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

            // 3. Поиск пользователя
            var user = await _userRepository.GetByEmailAsync(resetToken.UserEmail);
            if (user == null)
                return (false, "Пользователь не найден");

            // 4. Обновление пароля
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            // 5. Удаление токена (одноразовость)
            _db.PasswordResetTokens.Remove(resetToken);
            await _db.SaveChangesAsync();

            return (true, "Пароль успешно изменён");
        }
    }
}