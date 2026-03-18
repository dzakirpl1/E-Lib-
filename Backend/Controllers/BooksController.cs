using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ELib.API.Data;
using ELib.API.DTOs;
using ELib.API.Models;

namespace ELib.API.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _db;

    public BooksController(AppDbContext db)
    {
        _db = db;
    }

    // ── Helper: ambil role dari header request ────────────────────
    // Frontend wajib kirim header: X-User-Role: Admin / Pengunjung
    private string GetUserRole()
    {
        Request.Headers.TryGetValue("X-User-Role", out var role);
        return role.ToString();
    }

    // ─────────────────────────────────────────────
    // GET /api/books — Semua role bisa akses
    // ─────────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books = await _db.Books
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BookDto
            {
                Id        = b.Id,
                Title     = b.Title,
                Author    = b.Author,
                Category  = b.Category,
                Status    = b.Status,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();

        return Ok(new BookListResponse { Success = true, Data = books });
    }

    // ─────────────────────────────────────────────
    // GET /api/books/{id} — Semua role bisa akses
    // ─────────────────────────────────────────────
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _db.Books.FindAsync(id);

        if (book == null)
            return NotFound(new BookResponse
            {
                Success = false,
                Message = $"Buku dengan ID {id} tidak ditemukan."
            });

        return Ok(new BookResponse
        {
            Success = true,
            Data = new BookDto
            {
                Id        = book.Id,
                Title     = book.Title,
                Author    = book.Author,
                Category  = book.Category,
                Status    = book.Status,
                CreatedAt = book.CreatedAt
            }
        });
    }

    // ─────────────────────────────────────────────
    // POST /api/books — ✅ HANYA ADMIN
    // ─────────────────────────────────────────────
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookRequest req)
    {
        // ✅ Cek role — hanya Admin yang boleh tambah buku
        if (GetUserRole() != "Admin")
            return StatusCode(403, new BookResponse
            {
                Success = false,
                Message = "Akses ditolak. Hanya Admin yang bisa menambah buku."
            });

        if (string.IsNullOrWhiteSpace(req.Title) ||
            string.IsNullOrWhiteSpace(req.Author) ||
            string.IsNullOrWhiteSpace(req.Category))
        {
            return BadRequest(new BookResponse
            {
                Success = false,
                Message = "Judul, penulis, dan kategori wajib diisi."
            });
        }

        var userExists = await _db.Users.AnyAsync(u => u.Id == req.UserId);
        if (!userExists)
            return BadRequest(new BookResponse
            {
                Success = false,
                Message = "User tidak ditemukan."
            });

        var newBook = new Book
        {
            Title    = req.Title,
            Author   = req.Author,
            Category = req.Category,
            Status   = "Tersedia",
            UserId   = req.UserId
        };

        _db.Books.Add(newBook);
        await _db.SaveChangesAsync();

        return Ok(new BookResponse
        {
            Success = true,
            Message = "Buku berhasil ditambahkan!",
            Data = new BookDto
            {
                Id        = newBook.Id,
                Title     = newBook.Title,
                Author    = newBook.Author,
                Category  = newBook.Category,
                Status    = newBook.Status,
                CreatedAt = newBook.CreatedAt
            }
        });
    }

    // ─────────────────────────────────────────────
    // PUT /api/books/{id}
    // ✅ Admin  : bisa update semua field
    // ✅ Pengunjung : hanya bisa ubah status jadi "Dipinjam"
    // ─────────────────────────────────────────────
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBookRequest req)
    {
        var role = GetUserRole();

        // ✅ Pengunjung hanya boleh mengubah status, tidak field lain
        if (role == "Pengunjung")
        {
            // Tolak kalau pengunjung coba ubah field selain status
            if (req.Title != null || req.Author != null || req.Category != null)
                return StatusCode(403, new BookResponse
                {
                    Success = false,
                    Message = "Akses ditolak. Pengunjung hanya bisa mengubah status pinjam."
                });

            // Pengunjung hanya bisa set status ke "Dipinjam"
            if (req.Status != "Dipinjam")
                return BadRequest(new BookResponse
                {
                    Success = false,
                    Message = "Pengunjung hanya bisa meminjam buku (status: Dipinjam)."
                });
        }

        var book = await _db.Books.FindAsync(id);
        if (book == null)
            return NotFound(new BookResponse
            {
                Success = false,
                Message = $"Buku dengan ID {id} tidak ditemukan."
            });

        // Cek buku sudah dipinjam
        if (req.Status == "Dipinjam" && book.Status == "Dipinjam")
            return BadRequest(new BookResponse
            {
                Success = false,
                Message = "Buku ini sudah dipinjam."
            });

        // Validasi nilai status
        if (req.Status != null && req.Status != "Tersedia" && req.Status != "Dipinjam")
            return BadRequest(new BookResponse
            {
                Success = false,
                Message = "Status hanya boleh 'Tersedia' atau 'Dipinjam'."
            });

        // Update field (Admin bisa ubah semua, Pengunjung hanya status)
        if (req.Title != null)    book.Title    = req.Title;
        if (req.Author != null)   book.Author   = req.Author;
        if (req.Category != null) book.Category = req.Category;
        if (req.Status != null)   book.Status   = req.Status;

        await _db.SaveChangesAsync();

        return Ok(new BookResponse
        {
            Success = true,
            Message = "Buku berhasil diperbarui!",
            Data = new BookDto
            {
                Id        = book.Id,
                Title     = book.Title,
                Author    = book.Author,
                Category  = book.Category,
                Status    = book.Status,
                CreatedAt = book.CreatedAt
            }
        });
    }

    // ─────────────────────────────────────────────
    // DELETE /api/books/{id} — ✅ HANYA ADMIN
    // ─────────────────────────────────────────────
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // ✅ Cek role — hanya Admin yang boleh hapus buku
        if (GetUserRole() != "Admin")
            return StatusCode(403, new BookResponse
            {
                Success = false,
                Message = "Akses ditolak. Hanya Admin yang bisa menghapus buku."
            });

        var book = await _db.Books.FindAsync(id);
        if (book == null)
            return NotFound(new BookResponse
            {
                Success = false,
                Message = $"Buku dengan ID {id} tidak ditemukan."
            });

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();

        return Ok(new BookResponse
        {
            Success = true,
            Message = "Buku berhasil dihapus!"
        });
    }
}
