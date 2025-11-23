using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Domain.Entities.Booking;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using AgriRental.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AgriRental.Infrastructure.Repositories;

public class EFBookingRepository : IBookingRepository
{
    private readonly AgriRentalDbContext _context;

    public EFBookingRepository(AgriRentalDbContext context)
    {
        _context = context;
    }

    public async Task<Booking?> GetByIdAsync(BookingId id, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<Booking?> GetByIdWithDetailsAsync(BookingId id, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Farmer)
            .Include(b => b.Machine)
                .ThenInclude(m => m.Owner)
            .Include(b => b.Worker)
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Booking>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Machine)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Booking>> GetByFarmerIdAsync(UserId farmerId, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Machine)
            .Where(b => b.FarmerId == farmerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Booking>> GetByMachineIdAsync(MachineId machineId, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Farmer)
            .Where(b => b.MachineId == machineId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Booking>> GetByOwnerIdAsync(UserId ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Machine)
            .Include(b => b.Farmer)
            .Where(b => b.Machine.OwnerId == ownerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Booking>> GetByWorkerIdAsync(WorkerId workerId, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Machine)
            .Include(b => b.Farmer)
            .Where(b => b.WorkerId == workerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Booking>> GetByStatusAsync(BookingStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Machine)
            .Include(b => b.Farmer)
            .Where(b => b.Status == status)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Booking>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Machine)
            .Include(b => b.Farmer)
            .Where(b => b.StartDate >= startDate && b.EndDate <= endDate)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Booking> AddAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        await _context.Bookings.AddAsync(booking, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return booking;
    }

    public async Task UpdateAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateStatusAsync(BookingId id, BookingStatus status, CancellationToken cancellationToken = default)
    {
        var booking = await GetByIdAsync(id, cancellationToken);
        if (booking != null)
        {
            booking.Status = status;
            booking.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> HasConflictAsync(MachineId machineId, DateTime startDate, DateTime endDate, BookingId? excludeBookingId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Bookings
            .Where(b => b.MachineId == machineId &&
                       b.StartDate <= endDate &&
                       b.EndDate >= startDate &&
                       b.Status != BookingStatus.CancelledByFarmer &&
                       b.Status != BookingStatus.CancelledByOwner &&
                       b.Status != BookingStatus.CancelledDueToWeather &&
                       b.Status != BookingStatus.Rejected);

        if (excludeBookingId.HasValue)
        {
            query = query.Where(b => b.Id != excludeBookingId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(BookingId id, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings.AnyAsync(b => b.Id == id, cancellationToken);
    }
}
