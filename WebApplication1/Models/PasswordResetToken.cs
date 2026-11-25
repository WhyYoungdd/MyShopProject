using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class PasswordResetToken
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Token { get; set; }        // ← добавлено required

        [Required]
        [EmailAddress]
        public required string UserEmail { get; set; }    // ← добавлено required

        [Required]
        public DateTime ExpiryDate { get; set; }

        public bool IsExpired => DateTime.UtcNow > ExpiryDate;
    }
}