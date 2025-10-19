using AuroraUniversity.Domain.ValueObjects;

namespace AuroraUniversity.Domain.Entities;

public class Module
{
    public long Id { get; set; }
    public required string Code { get; set; }
    public required string Title { get; set; }
    public int Credits { get; set; } = 15;
    public long ResponsibleStaffId { get; set; } // Out of scope details
    public ICollection<Student> Students { get; set; } = new List<Student>();
    public ICollection<SeminarGroup> SeminarGroups { get; set; } = new List<SeminarGroup>();
    public ICollection<AssessmentItem> AssessmentItems { get; set; } = new List<AssessmentItem>();
}
