using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Application.Models.Request;
using AgriRental.Domain.Entities.Worker;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using Mapster;
using System.Text.Json;

namespace AgriRental.Application.Services;

public class WorkerService : IWorkerService
{
    private readonly IWorkerRepository _workerRepository;
    private readonly IUserRepository _userRepository;

    public WorkerService(IWorkerRepository workerRepository, IUserRepository userRepository)
    {
        _workerRepository = workerRepository;
        _userRepository = userRepository;
    }

    public async Task<WorkerDto?> GetByIdAsync(WorkerId id, CancellationToken cancellationToken = default)
    {
        var worker = await _workerRepository.GetByIdAsync(id, cancellationToken);
        if (worker == null) return null;

        var user = await _userRepository.GetByIdAsync(worker.UserId, cancellationToken);
        var skills = string.IsNullOrEmpty(worker.MachineSkills)
            ? Enumerable.Empty<MachineType>()
            : JsonSerializer.Deserialize<IEnumerable<MachineType>>(worker.MachineSkills) ?? Enumerable.Empty<MachineType>();

        return new WorkerDto(
            worker.Id,
            worker.UserId,
            $"{user?.FirstName} {user?.LastName}",
            worker.Description,
            worker.YearsOfExperience,
            worker.HourlyRate,
            worker.DailyRate,
            skills,
            worker.Status,
            worker.VerificationStatus,
            worker.Location,
            worker.District,
            worker.City,
            worker.AverageRating,
            worker.TotalReviews,
            worker.TotalJobsCompleted
        );
    }

    public async Task<WorkerDto?> GetByUserIdAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        var worker = await _workerRepository.GetByUserIdAsync(userId, cancellationToken);
        if (worker == null) return null;

        return await GetByIdAsync(worker.Id, cancellationToken);
    }

    public async Task<IEnumerable<WorkerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var workers = await _workerRepository.GetAllAsync(cancellationToken);
        var result = new List<WorkerDto>();

        foreach (var worker in workers)
        {
            var dto = await GetByIdAsync(worker.Id, cancellationToken);
            if (dto != null) result.Add(dto);
        }

        return result;
    }

    public async Task<IEnumerable<WorkerDto>> SearchAsync(WorkerSearchRequest request, CancellationToken cancellationToken = default)
    {
        var workers = await _workerRepository.SearchAsync(
            request.District,
            request.Skill,
            request.MaxHourlyRate,
            cancellationToken);

        var result = new List<WorkerDto>();
        foreach (var worker in workers)
        {
            var dto = await GetByIdAsync(worker.Id, cancellationToken);
            if (dto != null) result.Add(dto);
        }

        return result;
    }

    public async Task<IEnumerable<WorkerDto>> GetAvailableAsync(DateTime date, string? district = null, MachineType? skill = null, CancellationToken cancellationToken = default)
    {
        var workers = await _workerRepository.GetAvailableAsync(date, district, cancellationToken);

        if (skill.HasValue)
        {
            workers = workers.Where(w =>
            {
                if (string.IsNullOrEmpty(w.MachineSkills)) return false;
                var skills = JsonSerializer.Deserialize<IEnumerable<MachineType>>(w.MachineSkills);
                return skills?.Contains(skill.Value) == true;
            });
        }

        var result = new List<WorkerDto>();
        foreach (var worker in workers)
        {
            var dto = await GetByIdAsync(worker.Id, cancellationToken);
            if (dto != null) result.Add(dto);
        }

        return result;
    }

    public async Task<WorkerDto> CreateAsync(WorkerCreateDto dto, CancellationToken cancellationToken = default)
    {
        var existingWorker = await _workerRepository.GetByUserIdAsync(dto.UserId, cancellationToken);
        if (existingWorker != null)
            throw new InvalidOperationException("User already has a worker profile");

        var worker = new Worker
        {
            Id = WorkerId.New(),
            UserId = dto.UserId,
            Description = dto.Description,
            YearsOfExperience = dto.YearsOfExperience,
            HourlyRate = dto.HourlyRate,
            DailyRate = dto.DailyRate,
            MachineSkills = JsonSerializer.Serialize(dto.MachineSkills),
            Location = dto.Location,
            District = dto.District,
            City = dto.City,
            IdProofUrl = dto.IdProofUrl,
            CertificateUrl = dto.CertificateUrl,
            Status = WorkerStatus.Available,
            VerificationStatus = VerificationStatus.Pending
        };

        await _workerRepository.AddAsync(worker, cancellationToken);

        return (await GetByIdAsync(worker.Id, cancellationToken))!;
    }

    public async Task<WorkerDto> UpdateAsync(WorkerId id, WorkerUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var worker = await _workerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Worker not found");

        if (dto.Description != null) worker.Description = dto.Description;
        if (dto.YearsOfExperience.HasValue) worker.YearsOfExperience = dto.YearsOfExperience.Value;
        if (dto.HourlyRate.HasValue) worker.HourlyRate = dto.HourlyRate.Value;
        if (dto.DailyRate.HasValue) worker.DailyRate = dto.DailyRate.Value;
        if (dto.MachineSkills != null) worker.MachineSkills = JsonSerializer.Serialize(dto.MachineSkills);
        if (dto.Location != null) worker.Location = dto.Location;
        if (dto.District != null) worker.District = dto.District;
        if (dto.City != null) worker.City = dto.City;
        if (dto.Status.HasValue) worker.Status = dto.Status.Value;

        worker.UpdatedAt = DateTime.UtcNow;

        await _workerRepository.UpdateAsync(worker, cancellationToken);

        return (await GetByIdAsync(worker.Id, cancellationToken))!;
    }

    public async Task DeleteAsync(WorkerId id, CancellationToken cancellationToken = default)
    {
        await _workerRepository.DeleteAsync(id, cancellationToken);
    }

    public async Task<WorkerDto> VerifyAsync(WorkerId id, VerificationStatus status, CancellationToken cancellationToken = default)
    {
        var worker = await _workerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Worker not found");

        worker.VerificationStatus = status;
        worker.UpdatedAt = DateTime.UtcNow;

        await _workerRepository.UpdateAsync(worker, cancellationToken);

        return (await GetByIdAsync(worker.Id, cancellationToken))!;
    }

    public async Task UpdateAvailabilityAsync(WorkerId id, IEnumerable<WorkerAvailabilityDto> availabilities, CancellationToken cancellationToken = default)
    {
        var worker = await _workerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Worker not found");

        worker.Availabilities.Clear();
        foreach (var availability in availabilities)
        {
            worker.Availabilities.Add(new WorkerAvailability
            {
                Id = Guid.NewGuid(),
                WorkerId = id,
                Date = availability.Date,
                StartTime = availability.StartTime,
                EndTime = availability.EndTime,
                IsAvailable = availability.IsAvailable,
                Notes = availability.Notes
            });
        }

        await _workerRepository.UpdateAsync(worker, cancellationToken);
    }
}
