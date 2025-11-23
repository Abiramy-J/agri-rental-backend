using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Dtos;
using AgriRental.Domain.Entities.Review;
using AgriRental.Domain.ValueObjects.Ids;
using Mapster;

namespace AgriRental.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IMachineRepository _machineRepository;
    private readonly IWorkerRepository _workerRepository;

    public ReviewService(
        IReviewRepository reviewRepository,
        IBookingRepository bookingRepository,
        IMachineRepository machineRepository,
        IWorkerRepository workerRepository)
    {
        _reviewRepository = reviewRepository;
        _bookingRepository = bookingRepository;
        _machineRepository = machineRepository;
        _workerRepository = workerRepository;
    }

    public async Task<ReviewDto?> GetByIdAsync(ReviewId id, CancellationToken cancellationToken = default)
    {
        var review = await _reviewRepository.GetByIdAsync(id, cancellationToken);
        return review?.Adapt<ReviewDto>();
    }

    public async Task<ReviewDto?> GetByBookingIdAsync(BookingId bookingId, CancellationToken cancellationToken = default)
    {
        var review = await _reviewRepository.GetByBookingIdAsync(bookingId, cancellationToken);
        return review?.Adapt<ReviewDto>();
    }

    public async Task<IEnumerable<ReviewDto>> GetByMachineIdAsync(MachineId machineId, CancellationToken cancellationToken = default)
    {
        var reviews = await _reviewRepository.GetByMachineIdAsync(machineId, cancellationToken);
        return reviews.Adapt<IEnumerable<ReviewDto>>();
    }

    public async Task<IEnumerable<ReviewDto>> GetByWorkerIdAsync(WorkerId workerId, CancellationToken cancellationToken = default)
    {
        var reviews = await _reviewRepository.GetByWorkerIdAsync(workerId, cancellationToken);
        return reviews.Adapt<IEnumerable<ReviewDto>>();
    }

    public async Task<ReviewDto> CreateAsync(ReviewCreateDto dto, CancellationToken cancellationToken = default)
    {
        var existingReview = await _reviewRepository.GetByBookingIdAsync(dto.BookingId, cancellationToken);
        if (existingReview != null)
            throw new InvalidOperationException("Review already exists for this booking");

        var booking = await _bookingRepository.GetByIdWithDetailsAsync(dto.BookingId, cancellationToken)
            ?? throw new InvalidOperationException("Booking not found");

        if (booking.Status != Domain.Enums.BookingStatus.Completed)
            throw new InvalidOperationException("Can only review completed bookings");

        var review = new Review
        {
            Id = ReviewId.New(),
            BookingId = dto.BookingId,
            ReviewerId = dto.ReviewerId,
            MachineId = booking.MachineId,
            WorkerId = booking.WorkerId,
            MachineRating = dto.MachineRating,
            WorkerRating = dto.WorkerRating,
            OwnerRating = dto.OwnerRating,
            MachineReviewText = dto.MachineReviewText,
            WorkerReviewText = dto.WorkerReviewText,
            OwnerReviewText = dto.OwnerReviewText
        };

        await _reviewRepository.AddAsync(review, cancellationToken);

        // Update machine rating
        var machineAvgRating = await _reviewRepository.GetAverageRatingForMachineAsync(booking.MachineId, cancellationToken);
        var machineReviewCount = await _reviewRepository.GetReviewCountForMachineAsync(booking.MachineId, cancellationToken);
        await _machineRepository.UpdateRatingAsync(booking.MachineId, machineAvgRating, machineReviewCount, cancellationToken);

        // Update worker rating if applicable
        if (booking.WorkerId.HasValue && dto.WorkerRating.HasValue)
        {
            var workerAvgRating = await _reviewRepository.GetAverageRatingForWorkerAsync(booking.WorkerId.Value, cancellationToken);
            var workerReviewCount = await _reviewRepository.GetReviewCountForWorkerAsync(booking.WorkerId.Value, cancellationToken);
            await _workerRepository.UpdateRatingAsync(booking.WorkerId.Value, workerAvgRating, workerReviewCount, cancellationToken);
        }

        return review.Adapt<ReviewDto>();
    }

    public async Task<ReviewDto> UpdateAsync(ReviewId id, ReviewUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var review = await _reviewRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Review not found");

        if (dto.MachineRating.HasValue) review.MachineRating = dto.MachineRating.Value;
        if (dto.WorkerRating.HasValue) review.WorkerRating = dto.WorkerRating.Value;
        if (dto.OwnerRating.HasValue) review.OwnerRating = dto.OwnerRating.Value;
        if (dto.MachineReviewText != null) review.MachineReviewText = dto.MachineReviewText;
        if (dto.WorkerReviewText != null) review.WorkerReviewText = dto.WorkerReviewText;
        if (dto.OwnerReviewText != null) review.OwnerReviewText = dto.OwnerReviewText;

        review.UpdatedAt = DateTime.UtcNow;

        await _reviewRepository.UpdateAsync(review, cancellationToken);
        return review.Adapt<ReviewDto>();
    }

    public async Task DeleteAsync(ReviewId id, CancellationToken cancellationToken = default)
    {
        await _reviewRepository.DeleteAsync(id, cancellationToken);
    }

    public async Task<ReviewDto> AddOwnerResponseAsync(ReviewId id, string response, CancellationToken cancellationToken = default)
    {
        var review = await _reviewRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("Review not found");

        review.OwnerResponse = response;
        review.OwnerResponseDate = DateTime.UtcNow;
        review.UpdatedAt = DateTime.UtcNow;

        await _reviewRepository.UpdateAsync(review, cancellationToken);
        return review.Adapt<ReviewDto>();
    }
}
