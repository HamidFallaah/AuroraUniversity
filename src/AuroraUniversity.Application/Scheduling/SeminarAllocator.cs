using AuroraUniversity.Domain.Entities;
using AuroraUniversity.Domain.ValueObjects;

namespace AuroraUniversity.Application.Scheduling;

public sealed class SeminarAllocator
{
    // HamidFallah: Kept deliberately simple and deterministic (sorted by Student.Id then group name)
    public (Dictionary<SeminarGroup, List<Student>> assignment, List<Student> unplaced)
        Allocate(Module module, IReadOnlyList<Student> enrolled, IReadOnlyDictionary<long, List<WeeklySlot>> studentOtherSessions)
    {
        var assignment = module.SeminarGroups.ToDictionary(g => g, _ => new List<Student>());
        var unplaced = new List<Student>();

        var groups = module.SeminarGroups.OrderBy(g => g.Name, StringComparer.Ordinal).ToList();
        var students = enrolled.OrderBy(s => s.Id).ToList();

        foreach (var s in students)
        {
            bool placed = false;
            var busy = studentOtherSessions.TryGetValue(s.Id, out var slots) ? slots : new List<WeeklySlot>();
            foreach (var g in groups)
            {
                if (assignment[g].Count >= g.Capacity) continue;
                if (busy.Any(b => b.Overlaps(g.Slot))) continue;

                assignment[g].Add(s);
                placed = true;
                break;
            }
            if (!placed) unplaced.Add(s);
        }

        return (assignment, unplaced);
    }
}
