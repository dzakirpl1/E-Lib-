using Microsoft.EntityFrameworkCore;
using ELib.API.Data;

var builder = WebApplication.CreateBuilder(args);

// ── 1. Daftarkan Services ────────────────────────────────────────

// Controllers (AuthController, BooksController, dll.)
builder.Services.AddControllers();

// Database — sambungkan ke PostgreSQL
// Connection string diambil dari appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS — izinkan request dari Next.js (localhost:3000)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowNextJS", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:3000",   // Next.js development
                "https://belajar-next-js-ruddy.vercel.app"  // Next.js production
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Swagger — dokumentasi API otomatis (bisa dicoba di browser)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ── 2. Jalankan Middleware ───────────────────────────────────────

// Swagger UI hanya aktif saat development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Buka http://localhost:5000/swagger untuk test API
}

app.UseCors("AllowNextJS");   // HARUS sebelum MapControllers!
app.UseAuthorization();
app.MapControllers();

// ── 3. Auto migrate database saat pertama kali jalan ───────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); // Seperti "prisma migrate deploy"
}

app.Run();
