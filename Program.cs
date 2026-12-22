
using Gorkhaliner.API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Neon PostgreSQL Connection
var connectionString =
    builder.Configuration["DATABASE_URL"];

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new Exception("Neon DATABASE_URL is missing.");
}

// Database Connection
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseNpgsql(connectionString)
);

// Controllers
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("GorkhaWebsite", policy =>
    {
        policy
            .WithOrigins(
                "https://gorkhaliner.com",
                "https://www.gorkhaliner.com"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("GorkhaWebsite");

app.MapGet("/health", () =>
    Results.Ok(new { status = "Online" })
);

app.MapControllers();

// Create database table if it does not exist
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await db.Database.EnsureCreatedAsync();
}

app.Run();
