using WebApplication1.Models;

namespace WebApplication1.Services.Discounts
{
    public class LargeOrderDiscountStrategy : IDiscountStrategy
    {
        private const decimal SumThreshold = 50000m;    // 50 000 ₸
        private const decimal DiscountPercent = 0.05m;  // 5%

        public string Name => $"Скидка за крупный заказ ({(int)(DiscountPercent * 100)}%)";

        public bool IsApplicable(Cart cart)
        {
            return cart.Total > SumThreshold;
        }

        public decimal CalculateDiscount(Cart cart)
        {
            return cart.Total * DiscountPercent;
        }
    }
}