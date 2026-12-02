using WebApplication1.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string Role { get; set; } = "Customer";

    public List<Product> Products { get; set; } = new();
}