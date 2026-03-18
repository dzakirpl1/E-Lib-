namespace ELib.API.DTOs;

// ── Request DTOs ──

public class CreateBookRequest
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int UserId { get; set; }
}

public class UpdateBookRequest
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? Category { get; set; }

    // Hanya "Tersedia" atau "Dipinjam"
    public string? Status { get; set; }
}

// ── Response DTOs ──

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class BookListResponse
{
    public bool Success { get; set; }
    public List<BookDto> Data { get; set; } = new();
}

public class BookResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public BookDto? Data { get; set; }
}
