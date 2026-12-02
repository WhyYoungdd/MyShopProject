using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Pages.Category
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<WebApplication1.Models.Category> Categories { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            //  ПРОВЕРКА РОЛИ 
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToPage("/Auth/Login");

            Categories = await _context.Categories.ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            //  ПРОВЕРКА РОЛИ 
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToPage("/Auth/Login");

            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}