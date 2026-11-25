using WebApplication1.Models;

namespace WebApplication1.Services.Discounts
{
    public class NoDiscountStrategy : IDiscountStrategy
    {
        public string Name => "Без скидки";

        // Всегда применима — но с нулевой скидкой
        public bool IsApplicable(Cart cart) => true;

        public decimal CalculateDiscount(Cart cart) => 0m;
    }
}