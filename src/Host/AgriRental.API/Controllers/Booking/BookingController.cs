using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.AspNetCore.Mvc;

namespace AgriRental.API.Controllers.Booking;

[ApiController]
[Route("api/[controller]")]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookingDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var booking = await _bookingService.GetByIdAsync(new BookingId(id), cancellationToken);
        if (booking == null) return NotFound();
        return Ok(booking);
    }

    [HttpGet("{id:guid}/details")]
    public async Task<ActionResult<BookingDetailDto>> GetDetailById(Guid id, CancellationToken cancellationToken)
    {
        var booking = await _bookingService.GetDetailByIdAsync(new BookingId(id), cancellationToken);
        if (booking == null) return NotFound();
        return Ok(booking);
    }

    [HttpGet("farmer/{farmerId:guid}")]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetByFarmer(Guid farmerId, CancellationToken cancellationToken)
    {
        var bookings = await _bookingService.GetByFarmerAsync(new UserId(farmerId), cancellationToken);
        return Ok(bookings);
    }

    [HttpGet("owner/{ownerId:guid}")]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetByOwner(Guid ownerId, CancellationToken cancellationToken)
    {
        var bookings = await _bookingService.GetByOwnerAsync(new UserId(ownerId), cancellationToken);
        return Ok(bookings);
    }

    [HttpGet("machine/{machineId:guid}")]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetByMachine(Guid machineId, CancellationToken cancellationToken)
    {
        var bookings = await _bookingService.GetByMachineAsync(new MachineId(machineId), cancellationToken);
        return Ok(bookings);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetByStatus(BookingStatus status, CancellationToken cancellationToken)
    {
        var bookings = await _bookingService.GetByStatusAsync(status, cancellationToken);
        return Ok(bookings);
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create([FromBody] BookingCreateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var booking = await _bookingService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = booking.Id.Value }, booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("calculate-price")]
    public async Task<ActionResult<BookingPriceResultDto>> CalculatePrice([FromBody] BookingPriceCalculationDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var priceResult = await _bookingService.CalculatePriceAsync(dto, cancellationToken);
            return Ok(priceResult);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("check-availability")]
    public async Task<ActionResult<bool>> CheckAvailability(
        [FromQuery] Guid machineId,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        CancellationToken cancellationToken)
    {
        var isAvailable = await _bookingService.CheckAvailabilityAsync(new MachineId(machineId), startDate, endDate, cancellationToken);
        return Ok(isAvailable);
    }

    [HttpPatch("{id:guid}/confirm")]
    public async Task<ActionResult<BookingDto>> Confirm(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var booking = await _bookingService.ConfirmAsync(new BookingId(id), cancellationToken);
            return Ok(booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id:guid}/reject")]
    public async Task<ActionResult<BookingDto>> Reject(Guid id, [FromQuery] string reason, CancellationToken cancellationToken)
    {
        try
        {
            var booking = await _bookingService.RejectAsync(new BookingId(id), reason, cancellationToken);
            return Ok(booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id:guid}/cancel")]
    public async Task<ActionResult<BookingDto>> Cancel(
        Guid id,
        [FromQuery] string reason,
        [FromQuery] bool isWeatherCancellation = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var booking = await _bookingService.CancelAsync(new BookingId(id), reason, isWeatherCancellation, cancellationToken);
            return Ok(booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id:guid}/start")]
    public async Task<ActionResult<BookingDto>> Start(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var booking = await _bookingService.StartAsync(new BookingId(id), cancellationToken);
            return Ok(booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<ActionResult<BookingDto>> Complete(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var booking = await _bookingService.CompleteAsync(new BookingId(id), cancellationToken);
            return Ok(booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
