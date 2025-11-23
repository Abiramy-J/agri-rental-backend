using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Domain.Entities.Review;
using AgriRental.Domain.ValueObjects.Ids;
using AgriRental.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AgriRental.Infrastructure.Repositories;

public class EFReviewRepository : IReviewRepository
{
    private readonly AgriRentalDbContext _context;

    public EFReviewRepository(AgriRentalDbContext context)
    {
        _context = context;
    }

    public async Task<Review?> GetByIdAsync(ReviewId id, CancellationToken cancellationToken = default)
    {
        return await _context.Reviews
            .Include(r => r.Reviewer)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<Review?> GetByBookingIdAsync(BookingId bookingId, CancellationToken cancellationToken = default)
    {
        return await _context.Reviews
            .Include(r => r.Reviewer)
            .FirstOrDefaultAsync(r => r.BookingId == bookingId, cancellationToken);
    }

    public async Task<IEnumerable<Review>> GetByMachineIdAsync(MachineId machineId, CancellationToken cancellationToken = default)
    {
        return await _context.Reviews
            .Include(r => r.Reviewer)
            .Where(r => r.MachineId == machineId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Review>> GetByWorkerIdAsync(WorkerId workerId, CancellationToken cancellationToken = default)
    {
        return await _context.Reviews
            .Include(r => r.Reviewer)
            .Where(r => r.WorkerId == workerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Review>> GetByReviewerIdAsync(UserId reviewerId, CancellationToken cancellationToken = default)
    {
        return await _context.Reviews
            .Where(r => r.ReviewerId == reviewerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Review> AddAsync(Review review, CancellationToken cancellationToken = default)
    {
        await _context.Reviews.AddAsync(review, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return review;
    }

    public async Task UpdateAsync(Review review, CancellationToken cancellationToken = default)
    {
        _context.Reviews.Update(review);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(ReviewId id, CancellationToken cancellationToken = default)
    {
        var review = await GetByIdAsync(id, cancellationToken);
        if (review != null)
        {
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<double> GetAverageRatingForMachineAsync(MachineId machineId, CancellationToken cancellationToken = default)
    {
        var reviews = await _context.Reviews
            .Where(r => r.MachineId == machineId)
            .ToListAsync(cancellationToken);

        return reviews.Any() ? reviews.Average(r => r.MachineRating) : 0;
    }

    public async Task<double> GetAverageRatingForWorkerAsync(WorkerId workerId, CancellationToken cancellationToken = default)
    {
        var reviews = await _context.Reviews
            .Where(r => r.WorkerId == workerId && r.WorkerRating.HasValue)
            .ToListAsync(cancellationToken);

        return reviews.Any() ? reviews.Average(r => r.WorkerRating!.Value) : 0;
    }

    public async Task<int> GetReviewCountForMachineAsync(MachineId machineId, CancellationToken cancellationToken = default)
    {
        return await _context.Reviews.CountAsync(r => r.MachineId == machineId, cancellationToken);
    }

    public async Task<int> GetReviewCountForWorkerAsync(WorkerId workerId, CancellationToken cancellationToken = default)
    {
        return await _context.Reviews.CountAsync(r => r.WorkerId == workerId && r.WorkerRating.HasValue, cancellationToken);
    }
}
