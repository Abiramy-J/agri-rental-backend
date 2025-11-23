using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Application.Models.Dtos;
using AgriRental.Application.Services;
using AgriRental.Domain.Entities.Booking;
using AgriRental.Domain.Entities.Machine;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using MediatR;
using Moq;
using Xunit;

namespace AgriRental.UnitTest.Services;

public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _bookingRepositoryMock;
    private readonly Mock<IMachineRepository> _machineRepositoryMock;
    private readonly Mock<IWorkerRepository> _workerRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IMediator> _mediatorMock;
    private readonly BookingService _bookingService;

    public BookingServiceTests()
    {
        _bookingRepositoryMock = new Mock<IBookingRepository>();
        _machineRepositoryMock = new Mock<IMachineRepository>();
        _workerRepositoryMock = new Mock<IWorkerRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _mediatorMock = new Mock<IMediator>();

        _bookingService = new BookingService(
            _bookingRepositoryMock.Object,
            _machineRepositoryMock.Object,
            _workerRepositoryMock.Object,
            _userRepositoryMock.Object,
            _mediatorMock.Object);
    }

    [Fact]
    public async Task CalculatePriceAsync_WithHourlyRate_ReturnsCorrectPrice()
    {
        // Arrange
        var machineId = MachineId.New();
        var machine = new Machine
        {
            Id = machineId,
            HourlyRate = 500m,
            DailyRate = 3000m
        };

        _machineRepositoryMock.Setup(r => r.GetByIdAsync(machineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(machine);

        var dto = new BookingPriceCalculationDto(
            machineId,
            null,
            DateTime.Today,
            DateTime.Today.AddDays(1),
            EstimatedHours: 5,
            LandAreaInAcres: null);

        // Act
        var price = await _bookingService.CalculatePriceAsync(dto);

        // Assert
        Assert.Equal(2500m, price); // 500 * 5 hours
    }

    [Fact]
    public async Task CalculatePriceAsync_WithPerAcreRate_ReturnsCorrectPrice()
    {
        // Arrange
        var machineId = MachineId.New();
        var machine = new Machine
        {
            Id = machineId,
            HourlyRate = 500m,
            PerAcreRate = 1000m
        };

        _machineRepositoryMock.Setup(r => r.GetByIdAsync(machineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(machine);

        var dto = new BookingPriceCalculationDto(
            machineId,
            null,
            DateTime.Today,
            DateTime.Today.AddDays(1),
            EstimatedHours: null,
            LandAreaInAcres: 3.5m);

        // Act
        var price = await _bookingService.CalculatePriceAsync(dto);

        // Assert
        Assert.Equal(3500m, price); // 1000 * 3.5 acres
    }

    [Fact]
    public async Task CheckAvailabilityAsync_WhenNoConflict_ReturnsTrue()
    {
        // Arrange
        var machineId = MachineId.New();
        var startDate = DateTime.Today.AddDays(1);
        var endDate = DateTime.Today.AddDays(2);

        _bookingRepositoryMock.Setup(r => r.HasConflictAsync(machineId, startDate, endDate, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var isAvailable = await _bookingService.CheckAvailabilityAsync(machineId, startDate, endDate);

        // Assert
        Assert.True(isAvailable);
    }

    [Fact]
    public async Task CheckAvailabilityAsync_WhenConflict_ReturnsFalse()
    {
        // Arrange
        var machineId = MachineId.New();
        var startDate = DateTime.Today.AddDays(1);
        var endDate = DateTime.Today.AddDays(2);

        _bookingRepositoryMock.Setup(r => r.HasConflictAsync(machineId, startDate, endDate, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var isAvailable = await _bookingService.CheckAvailabilityAsync(machineId, startDate, endDate);

        // Assert
        Assert.False(isAvailable);
    }

    [Fact]
    public async Task CreateAsync_WithUnavailableMachine_ThrowsException()
    {
        // Arrange
        var machineId = MachineId.New();
        var farmerId = UserId.New();

        var machine = new Machine
        {
            Id = machineId,
            Status = MachineStatus.UnderMaintenance
        };

        _machineRepositoryMock.Setup(r => r.GetByIdAsync(machineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(machine);

        var dto = new BookingCreateDto(
            farmerId,
            machineId,
            null,
            DateTime.Today.AddDays(1),
            DateTime.Today.AddDays(2),
            null,
            null,
            5,
            null,
            "Test Location",
            null,
            null,
            null,
            PaymentMethod.Online,
            false,
            null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _bookingService.CreateAsync(dto));
    }
}
