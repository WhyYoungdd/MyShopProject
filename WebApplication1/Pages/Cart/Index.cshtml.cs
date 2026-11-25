using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Carts;
using WebApplication1.Services.Discounts;

namespace WebApplication1.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly ICartService _cartService;
        private readonly DiscountCalculator _discountCalculator;

        public IndexModel(ICartService cartService, DiscountCalculator discountCalculator)
        {
            _cartService = cartService;
            _discountCalculator = discountCalculator;
        }

        public WebApplication1.Models.Cart? Cart { get; set; }
        public decimal Discount { get; set; }
        public string? DiscountName { get; set; }
        public decimal TotalToPay { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToPage("/Auth/Login");

            Cart = await _cartService.GetOrCreateCartAsync(userEmail);

            //  STRATEGY В ДЕЙСТВИИ 
            var (strategy, discount) = _discountCalculator.CalculateBest(Cart);
            Discount = discount;
            DiscountName = discount > 0 ? strategy.Name : null;
            TotalToPay = Cart.Total - discount;

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync(int cartItemId, int quantity)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToPage("/Auth/Login");

            await _cartService.UpdateQuantityAsync(userEmail, cartItemId, quantity);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRemoveAsync(int cartItemId)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToPage("/Auth/Login");

            await _cartService.RemoveItemAsync(userEmail, cartItemId);
            return RedirectToPage();
        }
    }
}