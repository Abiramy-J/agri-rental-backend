using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Worker;

public class WorkerAvailability : BaseEntity
{
    public Guid Id { get; set; }
    public WorkerId WorkerId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? Notes { get; set; }

    // Navigation Property
    public virtual Worker Worker { get; set; } = null!;
}
