using BookService.Data;
using BookService.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHealthChecks();

builder.Services.AddDbContext<BookDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("BooksDb"));

    options.UseSeeding((context, _) =>
    {
        if (!context.Set<Book>().Any())
        {
            context.Set<Book>().AddRange(BookData.Books);
            context.SaveChanges();
        }
    });

    options.UseAsyncSeeding(async (context, _, ct) =>
    {
        if (!await context.Set<Book>().AnyAsync(ct))
        {
            context.Set<Book>().AddRange(BookData.Books);
            await context.SaveChangesAsync(ct);
        }
    });
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(allowedOrigins ?? [])
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("Frontend");

app.MapControllers();

app.MapHealthChecks("/health");


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BookDbContext>();

    await db.Database.MigrateAsync();
}

app.Run();