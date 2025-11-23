using AgriRental.Application.IContext;
using AgriRental.Domain.Entities.Booking;
using AgriRental.Domain.Entities.Machine;
using AgriRental.Domain.Entities.Payment;
using AgriRental.Domain.Entities.Review;
using AgriRental.Domain.Entities.User;
using AgriRental.Domain.Entities.Worker;
using Microsoft.EntityFrameworkCore;

namespace AgriRental.Infrastructure.Context;

public class AgriRentalDbContext : DbContext, IAgriRentalDbContext
{
    public AgriRentalDbContext(DbContextOptions<AgriRentalDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Machine> Machines => Set<Machine>();
    public DbSet<MachineImage> MachineImages => Set<MachineImage>();
    public DbSet<MachineAvailability> MachineAvailabilities => Set<MachineAvailability>();
    public DbSet<MachineQuestion> MachineQuestions => Set<MachineQuestion>();
    public DbSet<MachineQuestionAnswer> MachineQuestionAnswers => Set<MachineQuestionAnswer>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Worker> Workers => Set<Worker>();
    public DbSet<WorkerAvailability> WorkerAvailabilities => Set<WorkerAvailability>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgriRentalDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Domain.Entities.BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = DateTime.UtcNow;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
