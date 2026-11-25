using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.Services.Carts;

namespace WebApplication1.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        private readonly ICartService _cartService;
        private readonly AppDbContext _db;

        public IndexModel(
            ICategoryService categoryService,
            ICartService cartService,
            AppDbContext db)
        {
            _categoryService = categoryService;
            _cartService = cartService;
            _db = db;
        }

        // Полный путь, чтобы не было конфликта с Pages/Category
        public List<WebApplication1.Models.Category> Categories { get; set; } = new();
        public List<Product> Products { get; set; } = new();

        public async Task OnGetAsync()
        {
            Categories = await _categoryService.GetAllCategoriesAsync();

            Products = await _db.Products
                .Include(p => p.Category)
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int productId, int quantity = 1)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToPage("/Auth/Login");

            var (success, error) = await _cartService.AddToCartAsync(userEmail, productId, quantity);

            TempData["CartMessage"] = success
                ? "✅ Товар добавлен в корзину"
                : $"❌ {error}";

            return RedirectToPage();
        }
    }
}