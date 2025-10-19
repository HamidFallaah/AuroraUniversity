using AuroraUniversity.Domain.ValueObjects;

namespace AuroraUniversity.Domain.Entities;

public class SeminarGroup
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public int Capacity { get; set; }
    public WeeklySlot Slot { get; set; }

    public long ModuleId { get; set; }
    public Module? Module { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
