using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Services;

namespace WebApplication1.Pages.Auth
{
    public class ResetPasswordModel : PageModel
    {
        private readonly IAuthService _authService;

        public ResetPasswordModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public string Token { get; set; } = string.Empty;

        [BindProperty]
        public string NewPassword { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public IActionResult OnGet(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                ErrorMessage = "Ссылка недействительна";
                return Page();
            }

            Token = token;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Token))
            {
                ErrorMessage = "Ссылка недействительна";
                return Page();
            }

            if (NewPassword != ConfirmPassword)
            {
                ErrorMessage = "Пароли не совпадают";
                return Page();
            }

            var (isSuccess, errorMessage) = await _authService.ResetPasswordAsync(Token, NewPassword);

            if (!isSuccess)
            {
                ErrorMessage = errorMessage;
                return Page();
            }

            TempData["SuccessMessage"] = "Пароль успешно изменён. Войдите с новым паролем.";
            return RedirectToPage("/Auth/Login");
        }
    }
}