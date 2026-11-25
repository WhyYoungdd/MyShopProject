using WebApplication1.Models;

namespace WebApplication1.Services.Discounts
{
    public class DiscountCalculator
    {
        private readonly IEnumerable<IDiscountStrategy> _strategies;

        // DI подставит ВСЕ зарегистрированные стратегии
        public DiscountCalculator(IEnumerable<IDiscountStrategy> strategies)
        {
            _strategies = strategies;
        }

        /// <summary>
        /// Перебирает все стратегии, выбирает ту, что даёт наибольшую скидку.
        /// </summary>
        public (IDiscountStrategy Strategy, decimal Discount) CalculateBest(Cart cart)
        {
            IDiscountStrategy? bestStrategy = null;
            decimal bestDiscount = 0m;

            foreach (var strategy in _strategies)
            {
                if (!strategy.IsApplicable(cart))
                    continue;

                var discount = strategy.CalculateDiscount(cart);

                if (discount > bestDiscount)
                {
                    bestDiscount = discount;
                    bestStrategy = strategy;
                }
            }

            // Если ни одна не сработала — берём NoDiscountStrategy
            bestStrategy ??= _strategies.OfType<NoDiscountStrategy>().First();

            return (bestStrategy, bestDiscount);
        }
    }
}