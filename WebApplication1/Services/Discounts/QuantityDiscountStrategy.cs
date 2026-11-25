using WebApplication1.Models;

namespace WebApplication1.Services.Discounts
{
    public class QuantityDiscountStrategy : IDiscountStrategy
    {
        private const int QuantityThreshold = 5;
        private const decimal DiscountPercent = 0.07m;  // 7%

        public string Name => $"Скидка за количество ({(int)(DiscountPercent * 100)}%)";

        public bool IsApplicable(Cart cart)
        {
            return cart.Count > QuantityThreshold;
        }

        public decimal CalculateDiscount(Cart cart)
        {
            return cart.Total * DiscountPercent;
        }
    }
}