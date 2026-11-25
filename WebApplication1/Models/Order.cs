using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public enum OrderStatus
    {
        New = 0,        // Новый
        Paid = 1,       // Оплачен
        Shipped = 2,    // Отправлен
        Delivered = 3,  // Доставлен
        Cancelled = 4   // Отменён
    }

    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserEmail { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public OrderStatus Status { get; set; } = OrderStatus.New;

        public decimal SubTotal { get; set; }   // Сумма без скидки
        public decimal Discount { get; set; }   // Размер скидки
        public decimal Total { get; set; }      // Итог

        public string? DiscountName { get; set; } // Например "Скидка за объём"

        public List<OrderItem> Items { get; set; } = new();
    }
}