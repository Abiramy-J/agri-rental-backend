using AgriRental.Domain.ValueObjects.Ids;

namespace AgriRental.Domain.Entities.Machine;

public class MachineImage : BaseEntity
{
    public Guid Id { get; set; }
    public MachineId MachineId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; } = false;
    public int DisplayOrder { get; set; } = 0;

    // Navigation Property
    public virtual Machine Machine { get; set; } = null!;
}
