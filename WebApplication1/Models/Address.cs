using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    /// <summary>
    /// Адрес доставки пользователя.
    /// </summary>
    public class Address
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserEmail { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Street { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string House { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Apartment { get; set; }

        [MaxLength(10)]
        public string? PostalCode { get; set; }

        public bool IsDefault { get; set; } = false;
    }
}