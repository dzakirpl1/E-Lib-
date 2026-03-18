namespace ELib.API.DTOs;

// ── Request DTOs ──

public class RegisterRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    // ✅ Role saat register: "Admin" atau "Pengunjung"
    // Kalau tidak diisi, default = "Pengunjung"
    public string Role { get; set; } = "Pengunjung";
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

// ── Response DTOs ──

public class AuthResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public UserDto? User { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // ✅ Role ikut dikirim ke frontend supaya bisa cek hak akses
    public string Role { get; set; } = string.Empty;
}
