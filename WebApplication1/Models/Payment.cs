using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public enum PaymentMethod
    {
        Card = 0,      // Банковская карта
        Cash = 1,      // Наличные
        Online = 2     // Онлайн-платёж
    }

    public enum PaymentStatus
    {
        Pending = 0,   // Ожидает
        Completed = 1, // Завершён
        Failed = 2,    // Ошибка
        Refunded = 3   // Возврат
    }

    /// <summary>
    /// Платёж по заказу.
    /// </summary>
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        public Order? Order { get; set; }

        public PaymentMethod Method { get; set; } = PaymentMethod.Card;

        public decimal Amount { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? PaidAt { get; set; }
    }
}