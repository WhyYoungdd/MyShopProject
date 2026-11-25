using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Services.Carts;
using WebApplication1.Services.Discounts;
using WebApplication1.Services.Orders;

namespace WebApplication1.Pages.Checkout
{
    public class IndexModel : PageModel
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly DiscountCalculator _discountCalculator;

        public IndexModel(
            ICartService cartService,
            IOrderService orderService,
            DiscountCalculator discountCalculator)
        {
            _cartService = cartService;
            _orderService = orderService;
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
            if (Cart.Items.Count == 0)
                return RedirectToPage("/Cart/Index");

            var (strategy, discount) = _discountCalculator.CalculateBest(Cart);
            Discount = discount;
            DiscountName = discount > 0 ? strategy.Name : null;
            TotalToPay = Cart.Total - discount;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToPage("/Auth/Login");

            var (success, error, order) = await _orderService.CheckoutAsync(userEmail);

            if (!success)
            {
                TempData["CheckoutError"] = error;
                return RedirectToPage("/Cart/Index");
            }

            TempData["CheckoutSuccess"] = $"✅ Заказ №{order!.Id} успешно оформлен!";
            return RedirectToPage("/Orders/Index");
        }
    }
}