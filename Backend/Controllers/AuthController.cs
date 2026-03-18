using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ELib.API.Data;
using ELib.API.DTOs;
using ELib.API.Models;

namespace ELib.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db)
    {
        _db = db;
    }

    // ─────────────────────────────────────────────
    // POST /api/auth/register
    // Body: { name, email, password, role }
    // ─────────────────────────────────────────────
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        // 1. Validasi input
        if (string.IsNullOrWhiteSpace(req.Name) ||
            string.IsNullOrWhiteSpace(req.Email) ||
            string.IsNullOrWhiteSpace(req.Password))
        {
            return BadRequest(new AuthResponse
            {
                Success = false,
                Message = "Nama, email, dan password wajib diisi."
            });
        }

        if (req.Password.Length < 6)
        {
            return BadRequest(new AuthResponse
            {
                Success = false,
                Message = "Password minimal 6 karakter."
            });
        }

        // 2. ✅ Validasi role — hanya boleh "Admin" atau "Pengunjung"
        if (req.Role != "Admin" && req.Role != "Pengunjung")
        {
            return BadRequest(new AuthResponse
            {
                Success = false,
                Message = "Role tidak valid. Pilih 'Admin' atau 'Pengunjung'."
            });
        }

        // 3. Cek email sudah dipakai
        var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        if (existingUser != null)
        {
            return Conflict(new AuthResponse
            {
                Success = false,
                Message = "Email sudah terdaftar. Silakan gunakan email lain."
            });
        }

        // 4. Simpan user baru dengan role-nya
        var newUser = new User
        {
            Name     = req.Name,
            Email    = req.Email,
            Password = req.Password,
            Role     = req.Role  // ✅ Simpan role
        };

        _db.Users.Add(newUser);
        await _db.SaveChangesAsync();

        return Ok(new AuthResponse
        {
            Success = true,
            Message = "Akun berhasil dibuat! Silakan login.",
            User = new UserDto
            {
                Id    = newUser.Id,
                Name  = newUser.Name,
                Email = newUser.Email,
                Role  = newUser.Role  // ✅ Kirim role ke frontend
            }
        });
    }

    // ─────────────────────────────────────────────
    // POST /api/auth/login
    // Body: { email, password }
    // ─────────────────────────────────────────────
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
        {
            return BadRequest(new AuthResponse
            {
                Success = false,
                Message = "Email dan password wajib diisi."
            });
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);

        if (user == null || user.Password != req.Password)
        {
            return Unauthorized(new AuthResponse
            {
                Success = false,
                Message = "Email atau password salah."
            });
        }

        return Ok(new AuthResponse
        {
            Success = true,
            Message = "Login berhasil!",
            User = new UserDto
            {
                Id    = user.Id,
                Name  = user.Name,
                Email = user.Email,
                Role  = user.Role  // ✅ Kirim role ke frontend
            }
        });
    }
}
