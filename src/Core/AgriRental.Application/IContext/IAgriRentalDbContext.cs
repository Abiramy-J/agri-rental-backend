namespace AgriRental.Application.IContext;

public interface IAgriRentalDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
