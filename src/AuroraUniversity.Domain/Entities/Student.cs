namespace AuroraUniversity.Domain.Entities;

public class Student
{
    public long Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string Email { get; set; } = string.Empty;

    public ICollection<Module> Modules { get; set; } = new List<Module>();

    public override string ToString() => $"{FirstName} {LastName}".Trim();
}
