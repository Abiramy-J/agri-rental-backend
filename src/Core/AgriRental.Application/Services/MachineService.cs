using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Application.Models.Request;
using AgriRental.Domain.Entities.Machine;
using AgriRental.Domain.Enums;
using AgriRental.Domain.Events.Machine;
using AgriRental.Domain.ValueObjects.Ids;
using Mapster;
using MediatR;

namespace AgriRental.Application.Services;

public class MachineService : IMachineService
{
    private readonly IMachineRepository _machineRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMediator _mediator;

    public MachineService(
        IMachineRepository machineRepository,
        IUserRepository userRepository,
        IMediator mediator)
    {
        _machineRepository = machineRepository;
        _userRepository = userRepository;
        _mediator = mediator;
    }

    public async Task<MachineDto?> GetByIdAsync(MachineId id, CancellationToken cancellationToken = default)
    {
        var machine = await _machineRepository.GetByIdAsync(id, cancellationToken);
        if (machine == null) return null;

        var owner = await _userRepository.GetByIdAsync(machine.OwnerId, cancellationToken);
        var dto = machine.Adapt<MachineDto>() with { OwnerName = $"{owner?.FirstName} {owner?.LastName}" };
        return dto;
    }

    public async Task<MachineDetailDto?> GetDetailByIdAsync(MachineId id, CancellationToken cancellationToken = default)
    {
        var machine = await _machineRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (machine == null) return null;

        var owner = await _userRepository.GetByIdAsync(machine.OwnerId, cancellationToken);

        var images = machine.Images
            .OrderBy(i => i.DisplayOrder)
            .Select(i => new MachineImageDto(i.Id, i.MachineId, i.ImageUrl, i.IsPrimary, i.DisplayOrder))
            .ToList();

        var availabilities = machine.Availabilities
            .Select(a => new MachineAvailabilityDto(a.Date, a.StartTime, a.EndTime, a.IsAvailable, a.Notes))
            .ToList();

        var questionAnswers = machine.QuestionAnswers
            .Select(qa => new MachineQuestionAnswerDto(qa.QuestionId, qa.Question?.QuestionText ?? "", qa.Answer))
            .ToList();

        return new MachineDetailDto(
            machine.Id,
            machine.OwnerId,
            $"{owner?.FirstName} {owner?.LastName}",
            owner?.PhoneNumber ?? "",
            machine.Name,
            machine.Description,
            machine.MachineType,
            machine.Status,
            machine.VerificationStatus,
            machine.HourlyRate,
            machine.DailyRate,
            machine.PerAcreRate,
            machine.Location,
            machine.District,
            machine.City,
            machine.Latitude,
            machine.Longitude,
            machine.Brand,
            machine.Model,
            machine.YearOfManufacture,
            machine.Condition,
            machine.HasOperator,
            machine.OperatorChargePerHour,
            machine.PrimaryImageUrl,
            machine.AverageRating,
            machine.TotalReviews,
            images,
            availabilities,
            questionAnswers,
            machine.CreatedAt
        );
    }

    public async Task<IEnumerable<MachineDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var machines = await _machineRepository.GetAllAsync(cancellationToken);
        // Only return approved machines for farmers to see
        var approvedMachines = machines.Where(m => m.VerificationStatus == VerificationStatus.Verified);
        return approvedMachines.Adapt<IEnumerable<MachineDto>>();
    }

    public async Task<IEnumerable<MachineDto>> GetAllForAdminAsync(CancellationToken cancellationToken = default)
    {
        var machines = await _machineRepository.GetAllForAdminAsync(cancellationToken);
        // Return ALL machines regardless of verification status for admin
        return machines.Adapt<IEnumerable<MachineDto>>();
    }

    public async Task<IEnumerable<MachineDto>> GetByOwnerAsync(UserId ownerId, CancellationToken cancellationToken = default)
    {
        var machines = await _machineRepository.GetByOwnerIdAsync(ownerId, cancellationToken);
        return machines.Adapt<IEnumerable<MachineDto>>();
    }

    public async Task<IEnumerable<MachineDto>> SearchAsync(MachineSearchRequest request, CancellationToken cancellationToken = default)
    {
        var machines = await _machineRepository.SearchAsync(
            request.SearchTerm,
            request.District,
            request.MachineType,
            request.MinPrice,
            request.MaxPrice,
            cancellationToken);

        // Only return approved machines for farmers to see
        var approvedMachines = machines.Where(m => m.VerificationStatus == VerificationStatus.Verified);
        return approvedMachines.Adapt<IEnumerable<MachineDto>>();
    }

    public async Task<IEnumerable<MachineDto>> GetAvailableAsync(DateTime startDate, DateTime endDate, string? district = null, MachineType? type = null, CancellationToken cancellationToken = default)
    {
        var machines = await _machineRepository.GetAvailableAsync(startDate, endDate, district, type, cancellationToken);
        // Only return approved machines for farmers to see
        var approvedMachines = machines.Where(m => m.VerificationStatus == VerificationStatus.Verified);
        return approvedMachines.Adapt<IEnumerable<MachineDto>>();
    }

    public async Task<MachineDto> CreateAsync(MachineCreateDto dto, UserId ownerId, CancellationToken cancellationToken = default)
    {
        var machine = new Machine
        {
            Id = MachineId.New(),
            OwnerId = ownerId,
            Name = dto.Name,
            Description = dto.Description,
            MachineType = dto.MachineType,
            HourlyRate = dto.HourlyRate,
            DailyRate = dto.DailyRate,
            PerAcreRate = dto.PerAcreRate,
            Location = dto.Location,
            District = dto.District,
            City = dto.City,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            Brand = dto.Brand,
            Model = dto.Model,
            YearOfManufacture = dto.YearOfManufacture,
            Condition = dto.Condition,
            HasOperator = dto.HasOperator,
            OperatorChargePerHour = dto.OperatorChargePerHour,
            Status = MachineStatus.Available,
            VerificationStatus = VerificationStatus.Pending
        };

        if (dto.ImageUrls?.Any() == true)
        {
            var isPrimary = true;
            foreach (var imageUrl in dto.ImageUrls)
            {
                machine.Images.Add(new MachineImage
                {
                    Id = Guid.NewGuid(),
                    MachineId = machine.Id,
                    ImageUrl = imageUrl,
                    IsPrimary = isPrimary
                });
                if (isPrimary)
                {
                    machine.PrimaryImageUrl = imageUrl;
                    isPrimary = false;
                }
            }
        }

        var createdMachine = await _machineRepository.AddAsync(machine, cancellationToken);

        await _mediator.Publish(new MachineListedEvent(
            createdMachine.Id,
            createdMachine.OwnerId,
            createdMachine.MachineType,
            createdMachine.Location), cancellationToken);

        return createdMachine.Adapt<MachineDto>();
    }

    public async Task<MachineDto> UpdateAsync(MachineId id, MachineUpdateDto dto, CancellationToken cancellationToken = default)

    {
        var machine = await _machineRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Machine not found");

        if (dto.Name != null) machine.Name = dto.Name;
        if (dto.Description != null) machine.Description = dto.Description;
        if (dto.HourlyRate.HasValue) machine.HourlyRate = dto.HourlyRate.Value;
        if (dto.DailyRate.HasValue) machine.DailyRate = dto.DailyRate.Value;
        if (dto.PerAcreRate.HasValue) machine.PerAcreRate = dto.PerAcreRate.Value;
        if (dto.Location != null) machine.Location = dto.Location;
        if (dto.District != null) machine.District = dto.District;
        if (dto.City != null) machine.City = dto.City;
        if (dto.Latitude.HasValue) machine.Latitude = dto.Latitude.Value;
        if (dto.Longitude.HasValue) machine.Longitude = dto.Longitude.Value;
        if (dto.Brand != null) machine.Brand = dto.Brand;
        if (dto.Model != null) machine.Model = dto.Model;
        if (dto.YearOfManufacture.HasValue) machine.YearOfManufacture = dto.YearOfManufacture.Value;
        if (dto.Condition != null) machine.Condition = dto.Condition;
        if (dto.Status.HasValue) machine.Status = dto.Status.Value;
        if (dto.HasOperator.HasValue) machine.HasOperator = dto.HasOperator.Value;
        if (dto.OperatorChargePerHour.HasValue) machine.OperatorChargePerHour = dto.OperatorChargePerHour.Value;

        machine.UpdatedAt = DateTime.UtcNow;

        await _machineRepository.UpdateAsync(machine, cancellationToken);
        return machine.Adapt<MachineDto>();
    }

    public async Task DeleteAsync(MachineId id, CancellationToken cancellationToken = default)
    {
        await _machineRepository.DeleteAsync(id, cancellationToken);
    }

    public async Task<MachineDto> VerifyAsync(MachineId id, VerificationStatus status, CancellationToken cancellationToken = default)
    {
        var machine = await _machineRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Machine not found");

        machine.VerificationStatus = status;
        machine.UpdatedAt = DateTime.UtcNow;

        await _machineRepository.UpdateAsync(machine, cancellationToken);

        if (status == VerificationStatus.Verified)
        {
            await _mediator.Publish(new MachineVerifiedEvent(machine.Id, machine.OwnerId), cancellationToken);
        }

        return machine.Adapt<MachineDto>();
    }

    public async Task UpdateAvailabilityAsync(MachineId id, IEnumerable<MachineAvailabilityDto> availabilities, CancellationToken cancellationToken = default)
    {
        var machine = await _machineRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Machine not found");

        machine.Availabilities.Clear();
        foreach (var availability in availabilities)
        {
            machine.Availabilities.Add(new MachineAvailability
            {
                Id = Guid.NewGuid(),
                MachineId = id,
                Date = availability.Date,
                StartTime = availability.StartTime,
                EndTime = availability.EndTime,
                IsAvailable = availability.IsAvailable,
                Notes = availability.Notes
            });
        }

        await _machineRepository.UpdateAsync(machine, cancellationToken);
    }

    public Task<IEnumerable<MachineQuestionDto>> GetQuestionsAsync(MachineType? type = null, CancellationToken cancellationToken = default)
    {
        // This would typically come from a repository
        // For now, returning a static list based on the BRD requirements
        var questions = new List<MachineQuestionDto>
        {
            new(MachineQuestionId.New(), "What type of machine is this?", "இது என்ன வகையான இயந்திரம்?", null, true, 1, "select", new[] { "Tractor", "Harvester", "Plough", "Seeder", "Sprayer" }),
            new(MachineQuestionId.New(), "What is the brand of your machine?", "உங்கள் இயந்திரத்தின் பிராண்ட் என்ன?", null, false, 2, "text", null),
            new(MachineQuestionId.New(), "What year was it manufactured?", "அது எந்த ஆண்டு தயாரிக்கப்பட்டது?", null, false, 3, "number", null),
            new(MachineQuestionId.New(), "What is the current condition?", "தற்போதைய நிலை என்ன?", null, true, 4, "select", new[] { "Excellent", "Good", "Fair" }),
            new(MachineQuestionId.New(), "Do you provide an operator?", "நீங்கள் ஆபரேட்டரை வழங்குகிறீர்களா?", null, true, 5, "boolean", null)
        };

        if (type.HasValue)
        {
            questions = questions.Where(q => q.ApplicableMachineType == null || q.ApplicableMachineType == type).ToList();
        }

        return Task.FromResult<IEnumerable<MachineQuestionDto>>(questions);
    }
}
