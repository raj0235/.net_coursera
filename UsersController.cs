using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.DTOs;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

/// <summary>
/// User Management API — CRUD endpoints.
///
/// All routes require a valid Bearer token in the Authorization header.
/// The AuthenticationMiddleware validates the token before this controller runs.
///
/// Activity 1 — Copilot was used to:
///   - Scaffold the initial CRUD skeleton from the prompt:
///     "Generate CRUD endpoints for a User entity in ASP.NET Core Web API."
///   - Add the [ApiController] attribute and explain its benefits
///     (automatic model-state validation, binding source inference).
///   - Suggest returning CreatedAtAction() for POST instead of plain 200 OK.
///
/// Activity 2 — Copilot was used to:
///   - Add try-catch blocks after the API crashed on null-reference access.
///   - Suggest moving validation logic into the service layer so the
///     controller stays thin.
///   - Add 409 Conflict for duplicate-email scenarios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger      = logger;
    }

    // ── GET /api/users  ──────────────────────────────────────────────────────────
    /// <summary>Returns all users. Optionally filter by role using ?role=admin.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetAll([FromQuery] string? role = null)
    {
        try
        {
            var users = _userService.GetAll(role);
            return Ok(new { count = users.Count(), users });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetAll");
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }

    // ── GET /api/users/{id}  ─────────────────────────────────────────────────────
    /// <summary>Returns the user with the specified ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        try
        {
            var user = _userService.GetById(id);
            if (user is null)
            {
                _logger.LogWarning("GetById: user {Id} not found", id);
                return NotFound(new { error = $"User with ID {id} was not found." });
            }

            return Ok(new { user });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetById({Id})", id);
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }

    // ── POST /api/users  ─────────────────────────────────────────────────────────
    /// <summary>
    /// Creates a new user. Returns 201 Created with a Location header.
    /// [ApiController] automatically returns 400 if model validation fails.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] CreateUserDto dto)
    {
        // ModelState is validated automatically by [ApiController].
        // If any DataAnnotation rule fails, ASP.NET returns 400 before we get here.
        try
        {
            var (user, error) = _userService.Create(dto);

            if (user is null)
            {
                _logger.LogWarning("Create: conflict — {Error}", error);
                return Conflict(new { error });
            }

            _logger.LogInformation("Create: user {Id} ({Email}) created", user.Id, user.Email);

            // Copilot suggested CreatedAtAction so the response includes a Location header
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, new { message = "User created successfully.", user });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in Create");
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }

    // ── PUT /api/users/{id}  ─────────────────────────────────────────────────────
    /// <summary>
    /// Updates an existing user. Only fields that are present in the request body are changed.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Update(int id, [FromBody] UpdateUserDto dto)
    {
        try
        {
            var (user, error) = _userService.Update(id, dto);

            if (user is null)
            {
                if (error == "Not found")
                {
                    _logger.LogWarning("Update: user {Id} not found", id);
                    return NotFound(new { error = $"User with ID {id} was not found." });
                }

                _logger.LogWarning("Update: conflict — {Error}", error);
                return Conflict(new { error });
            }

            _logger.LogInformation("Update: user {Id} updated", id);
            return Ok(new { message = "User updated successfully.", user });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in Update({Id})", id);
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }

    // ── DELETE /api/users/{id}  ──────────────────────────────────────────────────
    /// <summary>Deletes the user with the specified ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        try
        {
            var user = _userService.Delete(id);

            if (user is null)
            {
                _logger.LogWarning("Delete: user {Id} not found", id);
                return NotFound(new { error = $"User with ID {id} was not found." });
            }

            _logger.LogInformation("Delete: user {Id} deleted", id);
            return Ok(new { message = "User deleted successfully.", user });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in Delete({Id})", id);
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }
}
