
using Microsoft.EntityFrameworkCore;
using MotoPartsAPI.Data;
using MotoPartsAPI.DTOs.Users;
using MotoPartsAPI.Models;
using MotoPartsAPI.Services.Interfaces;
using MotoPartsAPI.Enums;

namespace MotoPartsAPI.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Select(u => MapToResponse(u))
            .ToListAsync(cancellationToken);
    }

    public async Task<UserResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        return user is null ? null : MapToResponse(user);
    }

    public async Task<UserResponseDto> CreateAsync(
        CreateUserDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ArgumentException(
                "Nombre, correo y contraseña son obligatorios.");
        }

        var email = request.Email.Trim().ToLowerInvariant();

        bool emailExists = await _context.Users
            .AnyAsync(u => u.Email == email, cancellationToken);

        if (emailExists)
            throw new InvalidOperationException(
                "Ya existe un usuario con ese correo.");

        if (!Enum.TryParse<UserRole>(
            request.Role, true, out var role))
        {
            throw new ArgumentException("El rol indicado no es válido.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                request.Password),
            Role = role,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToResponse(user);
    }

    public async Task<UserResponseDto?> UpdateAsync(
        int id,
        UpdateUserDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null)
            return null;

        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ArgumentException(
                "Nombre y correo son obligatorios.");
        }

        var email = request.Email.Trim().ToLowerInvariant();

        bool emailExists = await _context.Users.AnyAsync(
            u => u.Email == email && u.Id != id,
            cancellationToken);

        if (emailExists)
            throw new InvalidOperationException(
                "El correo ya está registrado por otro usuario.");

        if (!Enum.TryParse<UserRole>(
            request.Role, true, out var role))
        {
            throw new ArgumentException("El rol indicado no es válido.");
        }

        user.FullName = request.FullName.Trim();
        user.Email = email;
        user.Role = role;

        await _context.SaveChangesAsync(cancellationToken);

        return MapToResponse(user);
    }

    public async Task<bool> DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null)
            return false;

        user.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static UserResponseDto MapToResponse(User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }
}
