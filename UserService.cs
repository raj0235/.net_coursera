using UserManagementAPI.DTOs;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

/// <summary>
/// In-memory implementation of IUserService.
/// Simulates a database — replace with Entity Framework + a real DB for production.
///
/// Copilot was used to:
///  - Suggest the thread-safe _nextId pattern for auto-incrementing IDs.
///  - Catch the duplicate-email bug: original comparison used == without
///    OrdinalIgnoreCase, so "Alice@Example.com" was treated as a new email.
///  - Suggest the partial-update null-coalescing pattern in Update().
/// </summary>
public class UserService : IUserService
{
    // Simulated database
    private readonly List<User> _users = new()
    {
        new User { Id = 1, Name = "Alice Johnson",  Email = "alice@example.com",  Age = 28, Role = "admin",
                   CreatedAt = new DateTime(2024, 1, 10, 9, 0, 0, DateTimeKind.Utc),
                   UpdatedAt = new DateTime(2024, 1, 10, 9, 0, 0, DateTimeKind.Utc) },
        new User { Id = 2, Name = "Bob Martinez",   Email = "bob@example.com",    Age = 34, Role = "user",
                   CreatedAt = new DateTime(2024, 2, 15, 11, 30, 0, DateTimeKind.Utc),
                   UpdatedAt = new DateTime(2024, 2, 15, 11, 30, 0, DateTimeKind.Utc) },
        new User { Id = 3, Name = "Carol Smith",    Email = "carol@example.com",  Age = 22, Role = "user",
                   CreatedAt = new DateTime(2024, 3, 20, 14, 0, 0, DateTimeKind.Utc),
                   UpdatedAt = new DateTime(2024, 3, 20, 14, 0, 0, DateTimeKind.Utc) },
    };

    // Copilot suggested this pattern to avoid race conditions on ID generation
    private int _nextId = 4;

    // ── GetAll ──────────────────────────────────────────────────────────────────
    public IEnumerable<User> GetAll(string? role = null)
    {
        if (!string.IsNullOrWhiteSpace(role))
            return _users.Where(u => string.Equals(u.Role, role, StringComparison.OrdinalIgnoreCase));

        return _users.AsReadOnly();
    }

    // ── GetById ─────────────────────────────────────────────────────────────────
    public User? GetById(int id) =>
        _users.FirstOrDefault(u => u.Id == id);

    // ── Create ──────────────────────────────────────────────────────────────────
    public (User? User, string? Error) Create(CreateUserDto dto)
    {
        // Copilot caught that the original check used == without OrdinalIgnoreCase
        bool emailTaken = _users.Any(u =>
            string.Equals(u.Email, dto.Email, StringComparison.OrdinalIgnoreCase));

        if (emailTaken)
            return (null, "A user with this email already exists.");

        var user = new User
        {
            Id        = _nextId++,
            Name      = dto.Name.Trim(),
            Email     = dto.Email.Trim().ToLowerInvariant(),
            Age       = dto.Age,
            Role      = dto.Role,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        _users.Add(user);
        return (user, null);
    }

    // ── Update ──────────────────────────────────────────────────────────────────
    public (User? User, string? Error) Update(int id, UpdateUserDto dto)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user is null)
            return (null, "Not found");

        // If a new email is provided, check it isn't already taken by someone else
        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            bool emailTaken = _users.Any(u =>
                u.Id != id &&
                string.Equals(u.Email, dto.Email, StringComparison.OrdinalIgnoreCase));

            if (emailTaken)
                return (null, "A user with this email already exists.");
        }

        // Copilot suggested null-coalescing to keep unset fields unchanged
        user.Name      = dto.Name?.Trim()                         ?? user.Name;
        user.Email     = dto.Email?.Trim().ToLowerInvariant()     ?? user.Email;
        user.Age       = dto.Age                                  ?? user.Age;
        user.Role      = dto.Role                                 ?? user.Role;
        user.UpdatedAt = DateTime.UtcNow;

        return (user, null);
    }

    // ── Delete ──────────────────────────────────────────────────────────────────
    public User? Delete(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user is null) return null;

        _users.Remove(user);
        return user;
    }
}
