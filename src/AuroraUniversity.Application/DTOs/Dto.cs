namespace AuroraUniversity.Application.DTOs;

public sealed class StudentDto
{
    public long Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
}

public sealed class ModuleDto
{
    public long Id { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public int Credits { get; set; }
}

public sealed class SeminarGroupDto
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public int Capacity { get; set; }
    public string Day { get; set; } = "";
    public string Start { get; set; } = "";
    public string End { get; set; } = "";
}
