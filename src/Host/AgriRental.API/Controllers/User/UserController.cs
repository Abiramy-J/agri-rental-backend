using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.AspNetCore.Mvc;

namespace AgriRental.API.Controllers.User;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdAsync(new UserId(id), cancellationToken);
        if (user == null) return NotFound();
        return Ok(user);
    }

    [HttpGet("email/{email}")]
    public async Task<ActionResult<UserDto>> GetByEmail(string email, CancellationToken cancellationToken)
    {
        var user = await _userService.GetByEmailAsync(email, cancellationToken);
        if (user == null) return NotFound();
        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var user = await _userService.GetByEmailAsync(dto.Email, cancellationToken);

        if (user == null)
        {
            return Unauthorized(new { message = "Invalid email or password" });
        }

        var isValid = await _userService.ValidateCredentialsAsync(dto.Email, dto.Password, cancellationToken);

        if (!isValid)
        {
            return Unauthorized(new { message = "Invalid email or password" });
        }

        if (!user.IsActive)
        {
            return Unauthorized(new { message = "Account is inactive. Please contact support." });
        }

        // TODO: Replace with proper JWT token generation
        var token = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{user.Id.Value}:{user.Email}:{DateTime.UtcNow.AddDays(1).Ticks}"));

        var response = new LoginResponseDto(user, token);
        return Ok(response);
    }

    [HttpGet("type/{userType}")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetByType(UserType userType, CancellationToken cancellationToken)
    {
        var users = await _userService.GetByTypeAsync(userType, cancellationToken);
        return Ok(users);
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create([FromBody] UserCreateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = user.Id.Value }, user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserDto>> Update(Guid id, [FromBody] UserUpdateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userService.UpdateAsync(new UserId(id), dto, cancellationToken);
            return Ok(user);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _userService.DeleteAsync(new UserId(id), cancellationToken);
        return NoContent();
    }
}
