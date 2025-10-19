namespace AuroraUniversity.Domain.ValueObjects;

public readonly record struct WeeklySlot(DayOfWeek Day, TimeOnly Start, TimeOnly End)
{
    public WeeklySlot() : this(default, default, default) { }

    public WeeklySlot
    (
        DayOfWeek day,
        TimeOnly start,
        TimeOnly end,
        bool validate = true
    ) : this(day, start, end)
    {
        if (validate)
        {
            if (end <= start) throw new ArgumentException("End time must be after start time.");
        }
    }

    public bool Overlaps(WeeklySlot other) =>
        Day == other.Day && Start < other.End && other.Start < End;
}
