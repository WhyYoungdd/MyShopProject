using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserEmail { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Навигационное свойство — позиции корзины
        public List<CartItem> Items { get; set; } = new();

        // Вычисляемые свойства (НЕ колонки в БД)
        [NotMapped]
        public int Count => Items.Sum(i => i.Quantity);

        [NotMapped]
        public float Volume => Items.Sum(i => i.Product != null ? i.Product.Volume * i.Quantity : 0);

        [NotMapped]
        public decimal Total => Items.Sum(i => i.Product != null ? i.Product.Price * i.Quantity : 0);
    }
}