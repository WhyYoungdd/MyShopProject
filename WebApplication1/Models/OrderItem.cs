using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        public Order? Order { get; set; }

        // Снимок данных на момент заказа (важно!)
        [Required]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;   // Копия имени

        public decimal Price { get; set; }    // Цена на момент заказа
        public int Quantity { get; set; }

        [NotMapped]
        public decimal SubTotal => Price * Quantity;
    }
}