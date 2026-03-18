namespace ELib.API.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    // ✅ Role: "Admin" atau "Pengunjung"
    public string Role { get; set; } = "Pengunjung"; // Default = Pengunjung

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Book> Books { get; set; } = new();
}
