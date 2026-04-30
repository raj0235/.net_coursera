using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.DTOs;

// ─── Create ────────────────────────────────────────────────────────────────────

/// <summary>
/// Payload for POST /api/users — all fields required.
/// </summary>
public class CreateUserDto
{
    /// <summary>Full name of the user. Must be 2–100 characters.</summary>
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Valid email address. Must be unique.</summary>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Age in years. Must be between 1 and 120.</summary>
    [Range(1, 120, ErrorMessage = "Age must be between 1 and 120.")]
    public int Age { get; set; }

    /// <summary>Role: admin, user, or moderator. Defaults to 'user'.</summary>
    [RegularExpression("^(admin|user|moderator)$",
        ErrorMessage = "Role must be one of: admin, user, moderator.")]
    public string Role { get; set; } = "user";
}

// ─── Update ────────────────────────────────────────────────────────────────────

/// <summary>
/// Payload for PUT /api/users/{id} — all fields optional; only provided fields are updated.
/// </summary>
public class UpdateUserDto
{
    /// <summary>Updated name. If provided, must be 2–100 characters.</summary>
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string? Name { get; set; }

    /// <summary>Updated email. If provided, must be a valid email address.</summary>
    [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
    [StringLength(200)]
    public string? Email { get; set; }

    /// <summary>Updated age. If provided, must be between 1 and 120.</summary>
    [Range(1, 120, ErrorMessage = "Age must be between 1 and 120.")]
    public int? Age { get; set; }

    /// <summary>Updated role. If provided, must be admin, user, or moderator.</summary>
    [RegularExpression("^(admin|user|moderator)$",
        ErrorMessage = "Role must be one of: admin, user, moderator.")]
    public string? Role { get; set; }
}
