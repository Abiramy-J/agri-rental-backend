using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.ValueObjects.Ids;
using Microsoft.AspNetCore.Mvc;

namespace AgriRental.API.Controllers.Payment;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PaymentDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var payment = await _paymentService.GetByIdAsync(new PaymentId(id), cancellationToken);
        if (payment == null) return NotFound();
        return Ok(payment);
    }

    [HttpGet("booking/{bookingId:guid}")]
    public async Task<ActionResult<PaymentDto>> GetByBookingId(Guid bookingId, CancellationToken cancellationToken)
    {
        var payment = await _paymentService.GetByBookingIdAsync(new BookingId(bookingId), cancellationToken);
        if (payment == null) return NotFound();
        return Ok(payment);
    }

    [HttpGet("payer/{payerId:guid}")]
    public async Task<ActionResult<IEnumerable<PaymentDto>>> GetByPayerId(Guid payerId, CancellationToken cancellationToken)
    {
        var payments = await _paymentService.GetByPayerIdAsync(new UserId(payerId), cancellationToken);
        return Ok(payments);
    }

    [HttpGet("payee/{payeeId:guid}")]
    public async Task<ActionResult<IEnumerable<PaymentDto>>> GetByPayeeId(Guid payeeId, CancellationToken cancellationToken)
    {
        var payments = await _paymentService.GetByPayeeIdAsync(new UserId(payeeId), cancellationToken);
        return Ok(payments);
    }

    [HttpPost]
    public async Task<ActionResult<PaymentDto>> Create([FromBody] PaymentCreateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _paymentService.CreatePaymentAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = payment.Id.Value }, payment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("create-intent/{bookingId:guid}")]
    public async Task<ActionResult<string>> CreatePaymentIntent(Guid bookingId, CancellationToken cancellationToken)
    {
        try
        {
            var paymentIntentId = await _paymentService.CreatePaymentIntentAsync(new BookingId(bookingId), cancellationToken);
            return Ok(new { PaymentIntentId = paymentIntentId });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("process-online/{bookingId:guid}")]
    public async Task<ActionResult<PaymentDto>> ProcessOnlinePayment(Guid bookingId, [FromQuery] string paymentIntentId, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _paymentService.ProcessOnlinePaymentAsync(new BookingId(bookingId), paymentIntentId, cancellationToken);
            return Ok(payment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("confirm-cash/{bookingId:guid}")]
    public async Task<ActionResult<PaymentDto>> ConfirmCashPayment(Guid bookingId, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _paymentService.ConfirmCashPaymentAsync(new BookingId(bookingId), cancellationToken);
            return Ok(payment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id:guid}/refund")]
    public async Task<ActionResult<PaymentDto>> Refund(Guid id, [FromQuery] decimal amount, [FromQuery] string reason, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _paymentService.RefundAsync(new PaymentId(id), amount, reason, cancellationToken);
            return Ok(payment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
