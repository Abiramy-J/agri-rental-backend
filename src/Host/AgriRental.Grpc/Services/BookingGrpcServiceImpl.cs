using AgriRental.Application.Interfaces.IServices;
using AgriRental.Domain.ValueObjects.Ids;
using Grpc.Core;

namespace AgriRental.Grpc.Services;

public class BookingGrpcServiceImpl : BookingGrpcService.BookingGrpcServiceBase
{
    private readonly IBookingService _bookingService;
    private readonly ILogger<BookingGrpcServiceImpl> _logger;

    public BookingGrpcServiceImpl(IBookingService bookingService, ILogger<BookingGrpcServiceImpl> logger)
    {
        _bookingService = bookingService;
        _logger = logger;
    }

    public override async Task<BookingResponse> GetBooking(GetBookingRequest request, ServerCallContext context)
    {
        _logger.LogInformation("Getting booking with ID: {BookingId}", request.Id);

        var booking = await _bookingService.GetByIdAsync(new BookingId(Guid.Parse(request.Id)), context.CancellationToken);

        if (booking == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Booking not found"));
        }

        return MapToResponse(booking);
    }

    public override async Task<BookingsResponse> GetBookingsByFarmer(GetBookingsByUserRequest request, ServerCallContext context)
    {
        var bookings = await _bookingService.GetByFarmerAsync(new UserId(Guid.Parse(request.UserId)), context.CancellationToken);
        var bookingList = bookings.ToList();

        var response = new BookingsResponse { TotalCount = bookingList.Count };

        foreach (var booking in bookingList)
        {
            response.Bookings.Add(MapToResponse(booking));
        }

        return response;
    }

    public override async Task<BookingsResponse> GetBookingsByOwner(GetBookingsByUserRequest request, ServerCallContext context)
    {
        var bookings = await _bookingService.GetByOwnerAsync(new UserId(Guid.Parse(request.UserId)), context.CancellationToken);
        var bookingList = bookings.ToList();

        var response = new BookingsResponse { TotalCount = bookingList.Count };

        foreach (var booking in bookingList)
        {
            response.Bookings.Add(MapToResponse(booking));
        }

        return response;
    }

    public override async Task<AvailabilityResponse> CheckAvailability(CheckAvailabilityRequest request, ServerCallContext context)
    {
        var isAvailable = await _bookingService.CheckAvailabilityAsync(
            new MachineId(Guid.Parse(request.MachineId)),
            DateTime.Parse(request.StartDate),
            DateTime.Parse(request.EndDate),
            context.CancellationToken);

        return new AvailabilityResponse { IsAvailable = isAvailable };
    }

    private static BookingResponse MapToResponse(Application.Models.Dtos.BookingDto booking)
    {
        return new BookingResponse
        {
            Id = booking.Id.Value.ToString(),
            FarmerId = booking.FarmerId.Value.ToString(),
            FarmerName = booking.FarmerName,
            MachineId = booking.MachineId.Value.ToString(),
            MachineName = booking.MachineName,
            MachineType = (int)booking.MachineType,
            WorkerId = booking.WorkerId?.Value.ToString() ?? "",
            WorkerName = booking.WorkerName ?? "",
            BookingDate = booking.BookingDate.ToString("yyyy-MM-dd"),
            StartDate = booking.StartDate.ToString("yyyy-MM-dd"),
            EndDate = booking.EndDate.ToString("yyyy-MM-dd"),
            ServiceLocation = booking.ServiceLocation,
            TotalAmount = (double)booking.TotalAmount,
            Status = (int)booking.Status,
            PaymentMethod = (int)booking.PaymentMethod,
            IncludesWorker = booking.IncludesWorker
        };
    }
}
