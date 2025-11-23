using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Application.Models.Request;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.AspNetCore.Mvc;

namespace AgriRental.API.Controllers.Worker;

[ApiController]
[Route("api/[controller]")]
public class WorkerController : ControllerBase
{
    private readonly IWorkerService _workerService;

    public WorkerController(IWorkerService workerService)
    {
        _workerService = workerService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkerDto>>> GetAll(CancellationToken cancellationToken)
    {
        var workers = await _workerService.GetAllAsync(cancellationToken);
        return Ok(workers);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkerDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var worker = await _workerService.GetByIdAsync(new WorkerId(id), cancellationToken);
        if (worker == null) return NotFound();
        return Ok(worker);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<WorkerDto>> GetByUserId(Guid userId, CancellationToken cancellationToken)
    {
        var worker = await _workerService.GetByUserIdAsync(new UserId(userId), cancellationToken);
        if (worker == null) return NotFound();
        return Ok(worker);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<WorkerDto>>> Search([FromQuery] WorkerSearchRequest request, CancellationToken cancellationToken)
    {
        var workers = await _workerService.SearchAsync(request, cancellationToken);
        return Ok(workers);
    }

    [HttpGet("available")]
    public async Task<ActionResult<IEnumerable<WorkerDto>>> GetAvailable(
        [FromQuery] DateTime date,
        [FromQuery] string? district = null,
        [FromQuery] MachineType? skill = null,
        CancellationToken cancellationToken = default)
    {
        var workers = await _workerService.GetAvailableAsync(date, district, skill, cancellationToken);
        return Ok(workers);
    }

    [HttpPost]
    public async Task<ActionResult<WorkerDto>> Create([FromBody] WorkerCreateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var worker = await _workerService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = worker.Id.Value }, worker);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WorkerDto>> Update(Guid id, [FromBody] WorkerUpdateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var worker = await _workerService.UpdateAsync(new WorkerId(id), dto, cancellationToken);
            return Ok(worker);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _workerService.DeleteAsync(new WorkerId(id), cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:guid}/verify")]
    public async Task<ActionResult<WorkerDto>> Verify(Guid id, [FromQuery] VerificationStatus status, CancellationToken cancellationToken)
    {
        try
        {
            var worker = await _workerService.VerifyAsync(new WorkerId(id), status, cancellationToken);
            return Ok(worker);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut("{id:guid}/availability")]
    public async Task<IActionResult> UpdateAvailability(Guid id, [FromBody] IEnumerable<WorkerAvailabilityDto> availabilities, CancellationToken cancellationToken)
    {
        try
        {
            await _workerService.UpdateAvailabilityAsync(new WorkerId(id), availabilities, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
