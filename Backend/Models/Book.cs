namespace ELib.API.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    // "Tersedia" atau "Dipinjam"
    public string Status { get; set; } = "Tersedia";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key ke User (siapa yang menambahkan buku ini)
    public int UserId { get; set; }
    public User? User { get; set; }
}
