using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Domain.Entities.Worker;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using AgriRental.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AgriRental.Infrastructure.Repositories;

public class EFWorkerRepository : IWorkerRepository
{
    private readonly AgriRentalDbContext _context;

    public EFWorkerRepository(AgriRentalDbContext context)
    {
        _context = context;
    }

    public async Task<Worker?> GetByIdAsync(WorkerId id, CancellationToken cancellationToken = default)
    {
        return await _context.Workers
            .Include(w => w.User)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }

    public async Task<Worker?> GetByUserIdAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        return await _context.Workers
            .Include(w => w.User)
            .FirstOrDefaultAsync(w => w.UserId == userId, cancellationToken);
    }

    public async Task<IEnumerable<Worker>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Workers
            .Include(w => w.User)
            .Where(w => w.VerificationStatus == VerificationStatus.Verified)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Worker>> GetByLocationAsync(string district, string? city = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Workers
            .Include(w => w.User)
            .Where(w => w.District == district && w.VerificationStatus == VerificationStatus.Verified);

        if (!string.IsNullOrEmpty(city))
        {
            query = query.Where(w => w.City == city);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Worker>> GetBySkillAsync(MachineType machineType, CancellationToken cancellationToken = default)
    {
        var workers = await _context.Workers
            .Include(w => w.User)
            .Where(w => w.VerificationStatus == VerificationStatus.Verified && w.Status == WorkerStatus.Available)
            .ToListAsync(cancellationToken);

        return workers.Where(w =>
        {
            if (string.IsNullOrEmpty(w.MachineSkills)) return false;
            var skills = JsonSerializer.Deserialize<IEnumerable<MachineType>>(w.MachineSkills);
            return skills?.Contains(machineType) == true;
        });
    }

    public async Task<IEnumerable<Worker>> GetAvailableAsync(DateTime date, string? district = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Workers
            .Include(w => w.User)
            .Include(w => w.Availabilities)
            .Where(w => w.VerificationStatus == VerificationStatus.Verified && w.Status == WorkerStatus.Available);

        if (!string.IsNullOrEmpty(district))
        {
            query = query.Where(w => w.District == district);
        }

        var workers = await query.ToListAsync(cancellationToken);

        // Filter by availability for the specific date
        return workers.Where(w =>
        {
            var availability = w.Availabilities.FirstOrDefault(a => a.Date.Date == date.Date);
            return availability == null || availability.IsAvailable;
        });
    }

    public async Task<IEnumerable<Worker>> SearchAsync(string? district, MachineType? skill, decimal? maxRate, CancellationToken cancellationToken = default)
    {
        var query = _context.Workers
            .Include(w => w.User)
            .Where(w => w.VerificationStatus == VerificationStatus.Verified && w.Status == WorkerStatus.Available);

        if (!string.IsNullOrEmpty(district))
        {
            query = query.Where(w => w.District == district);
        }

        if (maxRate.HasValue)
        {
            query = query.Where(w => w.HourlyRate <= maxRate.Value);
        }

        var workers = await query.OrderByDescending(w => w.AverageRating).ToListAsync(cancellationToken);

        if (skill.HasValue)
        {
            workers = workers.Where(w =>
            {
                if (string.IsNullOrEmpty(w.MachineSkills)) return false;
                var skills = JsonSerializer.Deserialize<IEnumerable<MachineType>>(w.MachineSkills);
                return skills?.Contains(skill.Value) == true;
            }).ToList();
        }

        return workers;
    }

    public async Task<Worker> AddAsync(Worker worker, CancellationToken cancellationToken = default)
    {
        await _context.Workers.AddAsync(worker, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return worker;
    }

    public async Task UpdateAsync(Worker worker, CancellationToken cancellationToken = default)
    {
        _context.Workers.Update(worker);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(WorkerId id, CancellationToken cancellationToken = default)
    {
        var worker = await GetByIdAsync(id, cancellationToken);
        if (worker != null)
        {
            _context.Workers.Remove(worker);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(WorkerId id, CancellationToken cancellationToken = default)
    {
        return await _context.Workers.AnyAsync(w => w.Id == id, cancellationToken);
    }

    public async Task UpdateRatingAsync(WorkerId id, double newRating, int totalReviews, CancellationToken cancellationToken = default)
    {
        var worker = await GetByIdAsync(id, cancellationToken);
        if (worker != null)
        {
            worker.AverageRating = newRating;
            worker.TotalReviews = totalReviews;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
