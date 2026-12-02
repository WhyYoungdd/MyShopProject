using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Loggers;

namespace WebApplication1.Pages.Category
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public WebApplication1.Models.Category Category { get; set; } = default!;

        public IActionResult OnGet()
        {
            //  ПРОВЕРКА РОЛИ 
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToPage("/Auth/Login");

            InfoLogger.Instance.Log("Пользователь открыл страницу создания категории.");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            //  ПРОВЕРКА РОЛИ 
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToPage("/Auth/Login");

            if (!ModelState.IsValid)
            {
                WarningLogger.Instance.Log("Попытка создать категорию с неверными данными.");
                return Page();
            }

            try
            {
                _context.Categories.Add(Category);
                await _context.SaveChangesAsync();

                InfoLogger.Instance.Log($"Категория '{Category.Name}' успешно создана.");

                return RedirectToPage("/Category/Index");
            }
            catch (Exception ex)
            {
                ErrorLogger.Instance.Log($"Ошибка при сохранении категории: {ex.Message}");
                return Page();
            }
        }
    }
}