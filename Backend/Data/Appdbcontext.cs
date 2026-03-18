using Microsoft.EntityFrameworkCore;
using ELib.API.Models;

namespace ELib.API.Data;

// AppDbContext adalah pengganti Prisma di C#
// Di sini kita mendefinisikan tabel-tabel database
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Ini seperti "model" di Prisma — masing-masing jadi 1 tabel di database
    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Pastikan email user bersifat unik
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Relasi: User memiliki banyak Book
        modelBuilder.Entity<User>()
            .HasMany(u => u.Books)
            .WithOne(b => b.User)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed user default dulu (wajib ada sebelum seed buku karena ada foreign key)
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "Admin", Email = "admin@elib.com", Password = "admin123", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // Seed data awal — 3 buku default (UserId = 1 merujuk ke Admin di atas)
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Atomic Habits", Author = "James Clear", Category = "Self Dev", Status = "Tersedia", UserId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Book { Id = 2, Title = "Clean Code", Author = "Robert C. Martin", Category = "Programming", Status = "Dipinjam", UserId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Book { Id = 3, Title = "The Psychology of Money", Author = "Morgan Housel", Category = "Finance", Status = "Tersedia", UserId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
