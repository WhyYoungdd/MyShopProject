using WebApplication1.Models;

namespace WebApplication1.Services.Discounts
{
    /// <summary>
    /// Стратегия расчёта скидки.
    /// Каждая реализация — это одно правило скидки.
    /// </summary>
    public interface IDiscountStrategy
    {
        /// <summary>Название скидки (для сохранения в Order.DiscountName)</summary>
        string Name { get; }

        /// <summary>
        /// Проверяет, применима ли скидка к данной корзине.
        /// </summary>
        bool IsApplicable(Cart cart);

        /// <summary>
        /// Считает размер скидки в деньгах для данной корзины.
        /// </summary>
        decimal CalculateDiscount(Cart cart);
    }
}