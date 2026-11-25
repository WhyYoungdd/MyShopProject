using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages.Auth
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            // На случай, если кто-то перешёл по прямой ссылке /Auth/Logout
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }

        public IActionResult OnPost()
        {
            // Очищаем сессию
            HttpContext.Session.Clear();

            // Редирект на главную
            return RedirectToPage("/Index");
        }
    }
}