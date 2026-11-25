using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Services;

namespace WebApplication1.Pages.Auth
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly IAuthService _authService;

        public ForgotPasswordModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public string? ResetLink { get; set; }

        public void OnGet()
        {
            // Просто показываем форму
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "Введите email";
                return Page();
            }

            var token = await _authService.GeneratePasswordResetTokenAsync(Email);

            if (token == null)
            {
                // Не раскрываем, есть ли такой email (защита от перебора)
                ErrorMessage = "Пользователь с таким email не найден. Проверьте email.";
                return Page();
            }

            // Формируем ссылку
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            ResetLink = $"{baseUrl}/Auth/ResetPassword?token={token}";

            Success = true;
            return Page();
        }
    }
}