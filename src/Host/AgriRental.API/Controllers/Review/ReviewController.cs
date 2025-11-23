using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.AspNetCore.Mvc;

namespace AgriRental.API.Controllers.Review;

[ApiController]
[Route("api/[controller]")]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ReviewDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var review = await _reviewService.GetByIdAsync(new ReviewId(id), cancellationToken);
        if (review == null) return NotFound();
        return Ok(review);
    }

    [HttpGet("booking/{bookingId:guid}")]
    public async Task<ActionResult<ReviewDto>> GetByBookingId(Guid bookingId, CancellationToken cancellationToken)
    {
        var review = await _reviewService.GetByBookingIdAsync(new BookingId(bookingId), cancellationToken);
        if (review == null) return NotFound();
        return Ok(review);
    }

    [HttpGet("machine/{machineId:guid}")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetByMachineId(Guid machineId, CancellationToken cancellationToken)
    {
        var reviews = await _reviewService.GetByMachineIdAsync(new MachineId(machineId), cancellationToken);
        return Ok(reviews);
    }

    [HttpGet("worker/{workerId:guid}")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetByWorkerId(Guid workerId, CancellationToken cancellationToken)
    {
        var reviews = await _reviewService.GetByWorkerIdAsync(new WorkerId(workerId), cancellationToken);
        return Ok(reviews);
    }

    [HttpPost]
    public async Task<ActionResult<ReviewDto>> Create([FromBody] ReviewCreateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var review = await _reviewService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = review.Id.Value }, review);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ReviewDto>> Update(Guid id, [FromBody] ReviewUpdateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var review = await _reviewService.UpdateAsync(new ReviewId(id), dto, cancellationToken);
            return Ok(review);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _reviewService.DeleteAsync(new ReviewId(id), cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:guid}/owner-response")]
    public async Task<ActionResult<ReviewDto>> AddOwnerResponse(Guid id, [FromBody] string response, CancellationToken cancellationToken)
    {
        try
        {
            var review = await _reviewService.AddOwnerResponseAsync(new ReviewId(id), response, cancellationToken);
            return Ok(review);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
