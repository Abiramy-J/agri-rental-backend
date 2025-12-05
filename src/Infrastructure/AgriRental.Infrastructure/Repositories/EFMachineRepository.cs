using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Domain.Entities.Machine;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using AgriRental.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AgriRental.Infrastructure.Repositories;

public class EFMachineRepository : IMachineRepository
{
    private readonly AgriRentalDbContext _context;

    public EFMachineRepository(AgriRentalDbContext context)
    {
        _context = context;
    }

    public async Task<Machine?> GetByIdAsync(MachineId id, CancellationToken cancellationToken = default)
    {
        return await _context.Machines.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<Machine?> GetByIdWithDetailsAsync(MachineId id, CancellationToken cancellationToken = default)
    {
        return await _context.Machines
            .Include(m => m.Images)
            .Include(m => m.Availabilities)
            .Include(m => m.QuestionAnswers)
                .ThenInclude(qa => qa.Question)
            .Include(m => m.Owner)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Machine>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Machines
            .Where(m => m.VerificationStatus == VerificationStatus.Verified)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Machine>> GetAllForAdminAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Machines
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Machine>> GetByOwnerIdAsync(UserId ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.Machines
            .Where(m => m.OwnerId == ownerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Machine>> GetByTypeAsync(MachineType type, CancellationToken cancellationToken = default)
    {
        return await _context.Machines
            .Where(m => m.MachineType == type && m.VerificationStatus == VerificationStatus.Verified)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Machine>> GetByLocationAsync(string district, string? city = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Machines
            .Where(m => m.District == district && m.VerificationStatus == VerificationStatus.Verified);

        if (!string.IsNullOrEmpty(city))
        {
            query = query.Where(m => m.City == city);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Machine>> GetAvailableAsync(DateTime startDate, DateTime endDate, string? district = null, MachineType? type = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Machines
            .Where(m => m.Status == MachineStatus.Available && m.VerificationStatus == VerificationStatus.Verified);

        if (!string.IsNullOrEmpty(district))
        {
            query = query.Where(m => m.District == district);
        }

        if (type.HasValue)
        {
            query = query.Where(m => m.MachineType == type.Value);
        }

        // Exclude machines that have conflicting bookings
        var bookedMachineIds = await _context.Bookings
            .Where(b => b.StartDate <= endDate && b.EndDate >= startDate &&
                       b.Status != BookingStatus.CancelledByFarmer &&
                       b.Status != BookingStatus.CancelledByOwner &&
                       b.Status != BookingStatus.CancelledDueToWeather &&
                       b.Status != BookingStatus.Rejected)
            .Select(b => b.MachineId)
            .Distinct()
            .ToListAsync(cancellationToken);

        query = query.Where(m => !bookedMachineIds.Contains(m.Id));

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Machine>> SearchAsync(string? searchTerm, string? district, MachineType? type, decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken = default)
    {
        var query = _context.Machines
            .Where(m => m.VerificationStatus == VerificationStatus.Verified && m.Status == MachineStatus.Available);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(m => m.Name.Contains(searchTerm) ||
                                    (m.Description != null && m.Description.Contains(searchTerm)) ||
                                    (m.Brand != null && m.Brand.Contains(searchTerm)));
        }

        if (!string.IsNullOrEmpty(district))
        {
            query = query.Where(m => m.District == district);
        }

        if (type.HasValue)
        {
            query = query.Where(m => m.MachineType == type.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(m => m.HourlyRate >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(m => m.HourlyRate <= maxPrice.Value);
        }

        return await query.OrderByDescending(m => m.AverageRating).ToListAsync(cancellationToken);
    }

    public async Task<Machine> AddAsync(Machine machine, CancellationToken cancellationToken = default)
    {
        await _context.Machines.AddAsync(machine, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return machine;
    }

    public async Task UpdateAsync(Machine machine, CancellationToken cancellationToken = default)
    {
        _context.Machines.Update(machine);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(MachineId id, CancellationToken cancellationToken = default)
    {
        var machine = await GetByIdAsync(id, cancellationToken);
        if (machine != null)
        {
            _context.Machines.Remove(machine);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(MachineId id, CancellationToken cancellationToken = default)
    {
        return await _context.Machines.AnyAsync(m => m.Id == id, cancellationToken);
    }

    public async Task UpdateRatingAsync(MachineId id, double newRating, int totalReviews, CancellationToken cancellationToken = default)
    {
        var machine = await GetByIdAsync(id, cancellationToken);
        if (machine != null)
        {
            machine.AverageRating = newRating;
            machine.TotalReviews = totalReviews;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
