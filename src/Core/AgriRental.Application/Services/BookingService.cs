using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.Entities.Booking;
using AgriRental.Domain.Enums;
using AgriRental.Domain.Events.Booking;
using AgriRental.Domain.ValueObjects.Ids;
using Mapster;
using MediatR;

namespace AgriRental.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IMachineRepository _machineRepository;
    private readonly IWorkerRepository _workerRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMediator _mediator;
    private const decimal CommissionPercentage = 10m; // 10% commission

    public BookingService(
        IBookingRepository bookingRepository,
        IMachineRepository machineRepository,
        IWorkerRepository workerRepository,
        IUserRepository userRepository,
        IMediator mediator)
    {
        _bookingRepository = bookingRepository;
        _machineRepository = machineRepository;
        _workerRepository = workerRepository;
        _userRepository = userRepository;
        _mediator = mediator;
    }

    public async Task<BookingDto?> GetByIdAsync(BookingId id, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        return booking?.Adapt<BookingDto>();
    }

    public async Task<BookingDetailDto?> GetDetailByIdAsync(BookingId id, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        return booking?.Adapt<BookingDetailDto>();
    }

    public async Task<IEnumerable<BookingDto>> GetByFarmerAsync(UserId farmerId, CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetByFarmerIdAsync(farmerId, cancellationToken);
        return bookings.Adapt<IEnumerable<BookingDto>>();
    }

    public async Task<IEnumerable<BookingDto>> GetByOwnerAsync(UserId ownerId, CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetByOwnerIdAsync(ownerId, cancellationToken);
        return bookings.Adapt<IEnumerable<BookingDto>>();
    }

    public async Task<IEnumerable<BookingDto>> GetByMachineAsync(MachineId machineId, CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetByMachineIdAsync(machineId, cancellationToken);
        return bookings.Adapt<IEnumerable<BookingDto>>();
    }

    public async Task<IEnumerable<BookingDto>> GetByStatusAsync(BookingStatus status, CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetByStatusAsync(status, cancellationToken);
        return bookings.Adapt<IEnumerable<BookingDto>>();
    }

    public async Task<BookingDto> CreateAsync(BookingCreateDto dto, CancellationToken cancellationToken = default)
    {
        var machine = await _machineRepository.GetByIdAsync(dto.MachineId, cancellationToken)
            ?? throw new InvalidOperationException("Machine not found");

        if (machine.Status != MachineStatus.Available)
            throw new InvalidOperationException("Machine is not available");

        if (await _bookingRepository.HasConflictAsync(dto.MachineId, dto.StartDate, dto.EndDate, null, cancellationToken))
            throw new InvalidOperationException("Machine is already booked for the selected dates");

        var priceCalc = await CalculatePriceAsync(new BookingPriceCalculationDto(
            dto.MachineId,
            dto.WorkerId,
            dto.StartDate,
            dto.EndDate,
            dto.EstimatedHours,
            dto.LandAreaInAcres), cancellationToken);

        var machineCharge = priceCalc.MachineCharge;
        var workerCharge = priceCalc.WorkerCharge;
        var subTotal = priceCalc.SubTotal;
        var commissionAmount = priceCalc.CommissionAmount;
        var totalAmount = priceCalc.TotalAmount;

        var booking = new Booking
        {
            Id = BookingId.New(),
            FarmerId = dto.FarmerId,
            MachineId = dto.MachineId,
            WorkerId = dto.WorkerId,
            BookingDate = DateTime.UtcNow,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            EstimatedHours = dto.EstimatedHours,
            LandAreaInAcres = dto.LandAreaInAcres,
            ServiceLocation = dto.ServiceLocation,
            ServiceLocationDetails = dto.ServiceLocationDetails,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            MachineCharge = machineCharge,
            WorkerCharge = workerCharge > 0 ? workerCharge : null,
            SubTotal = subTotal,
            CommissionAmount = commissionAmount,
            CommissionPercentage = CommissionPercentage,
            TotalAmount = totalAmount,
            Status = BookingStatus.Pending,
            PaymentMethod = dto.PaymentMethod,
            IncludesWorker = dto.IncludesWorker,
            FarmerNotes = dto.FarmerNotes
        };

        var createdBooking = await _bookingRepository.AddAsync(booking, cancellationToken);

        await _mediator.Publish(new BookingCreatedEvent(
            createdBooking.Id,
            createdBooking.FarmerId,
            createdBooking.MachineId,
            machine.OwnerId,
            createdBooking.StartDate,
            createdBooking.EndDate), cancellationToken);

        return createdBooking.Adapt<BookingDto>();
    }

    public async Task<BookingDto> ConfirmAsync(BookingId id, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Booking not found");

        if (booking.Status != BookingStatus.Pending)
            throw new InvalidOperationException("Only pending bookings can be confirmed");

        booking.Status = BookingStatus.Confirmed;
        booking.UpdatedAt = DateTime.UtcNow;

        await _bookingRepository.UpdateAsync(booking, cancellationToken);

        await _mediator.Publish(new BookingConfirmedEvent(
            booking.Id,
            booking.FarmerId,
            booking.Machine.OwnerId), cancellationToken);

        return booking.Adapt<BookingDto>();
    }

    public async Task<BookingDto> RejectAsync(BookingId id, string reason, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Booking not found");

        if (booking.Status != BookingStatus.Pending)
            throw new InvalidOperationException("Only pending bookings can be rejected");

        booking.Status = BookingStatus.Rejected;
        booking.CancellationReason = reason;
        booking.UpdatedAt = DateTime.UtcNow;

        await _bookingRepository.UpdateAsync(booking, cancellationToken);

        await _mediator.Publish(new BookingRejectedEvent(
            booking.Id,
            booking.FarmerId,
            booking.Machine.OwnerId,
            reason), cancellationToken);

        return booking.Adapt<BookingDto>();
    }

    public async Task<BookingDto> CancelAsync(BookingId id, string reason, bool isWeatherCancellation = false, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Booking not found");

        if (booking.Status == BookingStatus.Completed)
            throw new InvalidOperationException("Completed bookings cannot be cancelled");

        booking.Status = isWeatherCancellation ? BookingStatus.CancelledDueToWeather : BookingStatus.CancelledByFarmer;
        booking.CancellationReason = reason;
        booking.CancelledAt = DateTime.UtcNow;
        booking.IsWeatherCancellation = isWeatherCancellation;
        booking.UpdatedAt = DateTime.UtcNow;

        await _bookingRepository.UpdateAsync(booking, cancellationToken);

        await _mediator.Publish(new BookingCancelledEvent(
            booking.Id,
            booking.FarmerId,
            booking.Machine.OwnerId,
            reason,
            isWeatherCancellation), cancellationToken);

        return booking.Adapt<BookingDto>();
    }

    public async Task<BookingDto> CompleteAsync(BookingId id, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Booking not found");

        if (booking.Status != BookingStatus.InProgress)
            throw new InvalidOperationException("Only in-progress bookings can be completed");

        booking.Status = BookingStatus.Completed;
        booking.UpdatedAt = DateTime.UtcNow;

        await _bookingRepository.UpdateAsync(booking, cancellationToken);

        await _mediator.Publish(new BookingCompletedEvent(
            booking.Id,
            booking.FarmerId,
            booking.Machine.OwnerId,
            booking.TotalAmount), cancellationToken);

        return booking.Adapt<BookingDto>();
    }

    public async Task<BookingDto> StartAsync(BookingId id, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Booking not found");

        if (booking.Status != BookingStatus.Confirmed)
            throw new InvalidOperationException("Only confirmed bookings can be started");

        booking.Status = BookingStatus.InProgress;
        booking.UpdatedAt = DateTime.UtcNow;

        await _bookingRepository.UpdateAsync(booking, cancellationToken);
        return booking.Adapt<BookingDto>();
    }

    public async Task<BookingPriceResultDto> CalculatePriceAsync(BookingPriceCalculationDto dto, CancellationToken cancellationToken = default)
    {
        var machine = await _machineRepository.GetByIdAsync(dto.MachineId, cancellationToken)
            ?? throw new InvalidOperationException("Machine not found");

        decimal machineCharge;

        if (dto.LandAreaInAcres.HasValue && machine.PerAcreRate.HasValue)
        {
            machineCharge = machine.PerAcreRate.Value * dto.LandAreaInAcres.Value;
        }
        else if (dto.EstimatedHours.HasValue)
        {
            machineCharge = machine.HourlyRate * dto.EstimatedHours.Value;
        }
        else
        {
            var days = (dto.EndDate - dto.StartDate).Days + 1;
            machineCharge = machine.DailyRate.HasValue ? machine.DailyRate.Value * days : machine.HourlyRate * 8 * days;
        }

        decimal workerCharge = 0;
        if (dto.WorkerId.HasValue)
        {
            var worker = await _workerRepository.GetByIdAsync(dto.WorkerId.Value, cancellationToken);
            if (worker != null && dto.EstimatedHours.HasValue)
            {
                workerCharge = worker.HourlyRate * dto.EstimatedHours.Value;
            }
        }

        decimal transportCharge = 0; // Can be added later based on distance calculation

        decimal subTotal = machineCharge + workerCharge + transportCharge;
        decimal commissionAmount = subTotal * (CommissionPercentage / 100);
        decimal totalAmount = subTotal + commissionAmount;

        return new BookingPriceResultDto(
            machineCharge,
            workerCharge,
            transportCharge,
            subTotal,
            commissionAmount,
            CommissionPercentage,
            totalAmount
        );
    }

    public async Task<bool> CheckAvailabilityAsync(MachineId machineId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return !await _bookingRepository.HasConflictAsync(machineId, startDate, endDate, null, cancellationToken);
    }
}
