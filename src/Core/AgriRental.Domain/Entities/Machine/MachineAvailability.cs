using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Machine;

public class MachineAvailability : BaseEntity
{
    public Guid Id { get; set; }
    public MachineId MachineId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? Notes { get; set; }

    // Navigation Property
    public virtual Machine Machine { get; set; } = null!;
}
