using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Application.Models.Request;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace AgriRental.API.Controllers.Machine;

[ApiController]
[Route("api/[controller]")]
public class MachineController : ControllerBase
{
    private readonly IMachineService _machineService;

    public MachineController(IMachineService machineService)
    {
        _machineService = machineService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MachineDto>>> GetAll(CancellationToken cancellationToken)
    {
        var machines = await _machineService.GetAllAsync(cancellationToken);
        return Ok(machines);
    }

    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<MachineDto>>> GetAllForAdmin(CancellationToken cancellationToken)
    {
        var machines = await _machineService.GetAllForAdminAsync(cancellationToken);
        return Ok(machines);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MachineDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var machine = await _machineService.GetByIdAsync(new MachineId(id), cancellationToken);
        if (machine == null) return NotFound();
        return Ok(machine);
    }

    [HttpGet("{id:guid}/details")]
    public async Task<ActionResult<MachineDetailDto>> GetDetailById(Guid id, CancellationToken cancellationToken)
    {
        var machine = await _machineService.GetDetailByIdAsync(new MachineId(id), cancellationToken);
        if (machine == null) return NotFound();
        return Ok(machine);
    }

    [HttpGet("owner/{ownerId:guid}")]
    public async Task<ActionResult<IEnumerable<MachineDto>>> GetByOwner(Guid ownerId, CancellationToken cancellationToken)
    {
        var machines = await _machineService.GetByOwnerAsync(new UserId(ownerId), cancellationToken);
        return Ok(machines);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<MachineDto>>> Search([FromQuery] MachineSearchRequest request, CancellationToken cancellationToken)
    {
        var machines = await _machineService.SearchAsync(request, cancellationToken);
        return Ok(machines);
    }

    [HttpGet("available")]
    public async Task<ActionResult<IEnumerable<MachineDto>>> GetAvailable(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] string? district = null,
        [FromQuery] MachineType? type = null,
        CancellationToken cancellationToken = default)
    {
        var machines = await _machineService.GetAvailableAsync(startDate, endDate, district, type, cancellationToken);
        return Ok(machines);
    }

    [HttpGet("questions")]
    public async Task<ActionResult<IEnumerable<MachineQuestionDto>>> GetQuestions([FromQuery] MachineType? type = null, CancellationToken cancellationToken = default)
    {
        var questions = await _machineService.GetQuestionsAsync(type, cancellationToken);
        return Ok(questions);
    }

    [HttpPost]
    public async Task<ActionResult<MachineDto>> Create([FromBody] MachineCreateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            // Extract userId from Authorization header
            var authHeader = Request.Headers.Authorization.ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return Unauthorized("Authorization token is required");
            }

            var token = authHeader.Substring("Bearer ".Length);
            var tokenJson = Encoding.UTF8.GetString(Convert.FromBase64String(token));
            var tokenData = JsonSerializer.Deserialize<JsonElement>(tokenJson);

            var userIdValue = tokenData.GetProperty("userId").GetProperty("value").GetString();
            if (string.IsNullOrEmpty(userIdValue) || !Guid.TryParse(userIdValue, out var userIdGuid))
            {
                return Unauthorized("Invalid user ID in token");
            }

            var ownerId = new UserId(userIdGuid);
            var machine = await _machineService.CreateAsync(dto, ownerId, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = machine.Id.Value }, machine);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MachineDto>> Update(Guid id, [FromBody] MachineUpdateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var machine = await _machineService.UpdateAsync(new MachineId(id), dto, cancellationToken);
            return Ok(machine);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _machineService.DeleteAsync(new MachineId(id), cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:guid}/verify")]
    public async Task<ActionResult<MachineDto>> Verify(Guid id, [FromQuery] VerificationStatus status, CancellationToken cancellationToken)
    {
        try
        {
            var machine = await _machineService.VerifyAsync(new MachineId(id), status, cancellationToken);
            return Ok(machine);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut("{id:guid}/availability")]
    public async Task<IActionResult> UpdateAvailability(Guid id, [FromBody] IEnumerable<MachineAvailabilityDto> availabilities, CancellationToken cancellationToken)
    {
        try
        {
            await _machineService.UpdateAvailabilityAsync(new MachineId(id), availabilities, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
