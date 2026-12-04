
using Microsoft.EntityFrameworkCore;
using MotoPartsAPI.Enums;
using MotoPartsAPI.Models;

namespace MotoPartsAPI.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        // Comprobar si ya existe un administrador
        bool adminExists = await context.Users
            .AnyAsync(u => u.Role == UserRole.Administrator);

        if (adminExists)
        {
            Console.WriteLine(
                "Ya existe un administrador. No se creó otro.");
            return;
        }

        // Obtener datos desde User Secrets
        var fullName = configuration["InitialAdmin:FullName"];
        var email = configuration["InitialAdmin:Email"];
        var password = configuration["InitialAdmin:Password"];

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Faltan los datos del administrador inicial.");
        }

        // Crear administrador
        var admin = new User
        {
            FullName = fullName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = UserRole.Administrator,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(admin);

        await context.SaveChangesAsync();

        Console.WriteLine(
            "Administrador inicial creado correctamente.");
    }
}
