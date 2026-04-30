using UserManagementAPI.DTOs;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

/// <summary>
/// Contract for user management operations.
/// Implementing this interface keeps the controller thin and testable.
/// </summary>
public interface IUserService
{
    /// <summary>Returns all users, optionally filtered by role.</summary>
    IEnumerable<User> GetAll(string? role = null);

    /// <summary>Returns the user with the given ID, or null if not found.</summary>
    User? GetById(int id);

    /// <summary>
    /// Creates a new user from the DTO.
    /// Returns (user, null) on success, or (null, errorMessage) if the email is already taken.
    /// </summary>
    (User? User, string? Error) Create(CreateUserDto dto);

    /// <summary>
    /// Updates an existing user.
    /// Returns (user, null) on success, (null, "Not found") if the ID doesn't exist,
    /// or (null, errorMessage) if the new email is taken.
    /// </summary>
    (User? User, string? Error) Update(int id, UpdateUserDto dto);

    /// <summary>
    /// Deletes the user with the given ID.
    /// Returns the deleted user, or null if not found.
    /// </summary>
    User? Delete(int id);
}
