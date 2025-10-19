using AuroraUniversity.Application.DTOs;
using AuroraUniversity.Domain.Entities;
using AuroraUniversity.Domain.ValueObjects;

namespace AuroraUniversity.Application.Mapping;

public static class ManualMappers
{
    public static StudentDto ToDto(this Student s) => new()
    {
        Id = s.Id,
        FirstName = s.FirstName,
        LastName = s.LastName,
        Email = s.Email
    };

    public static ModuleDto ToDto(this Module m) => new()
    {
        Id = m.Id,
        Code = m.Code,
        Title = m.Title,
        Credits = m.Credits
    };

    public static SeminarGroupDto ToDto(this SeminarGroup g) => new()
    {
        Id = g.Id,
        Name = g.Name,
        Capacity = g.Capacity,
        Day = g.Slot.Day.ToString(),
        Start = g.Slot.Start.ToString("HH:mm"),
        End = g.Slot.End.ToString("HH:mm")
    };

    public static WeeklySlot ToSlot(this SeminarGroupDto dto)
        => new(Enum.Parse<DayOfWeek>(dto.Day, ignoreCase: true),
               TimeOnly.Parse(dto.Start),
               TimeOnly.Parse(dto.End));
}
