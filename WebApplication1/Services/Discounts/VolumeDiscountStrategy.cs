using WebApplication1.Models;

namespace WebApplication1.Services.Discounts
{
    public class VolumeDiscountStrategy : IDiscountStrategy
    {
        private const float VolumeThreshold = 10f;      // 10 литров
        private const decimal DiscountPercent = 0.10m;  // 10%

        public string Name => $"Скидка за объём ({(int)(DiscountPercent * 100)}%)";

        public bool IsApplicable(Cart cart)
        {
            return cart.Volume > VolumeThreshold;
        }

        public decimal CalculateDiscount(Cart cart)
        {
            return cart.Total * DiscountPercent;
        }
    }
}