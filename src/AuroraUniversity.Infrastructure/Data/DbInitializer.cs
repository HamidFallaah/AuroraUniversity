using AuroraUniversity.Domain.Entities;
using AuroraUniversity.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AuroraUniversity.Infrastructure.Data;

// HamidFallah: Simple seed to let you run the API & tests quickly during the interview
public static class DbInitializer
{
    public static async Task SeedAsync(AuroraDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Students.AnyAsync()) return;

        var s1 = new Student { FirstName = "Ada", LastName = "Lovelace", Email = "ada@aurora.example" };
        var s2 = new Student { FirstName = "Alan", LastName = "Turing", Email = "alan@aurora.example" };
        var s3 = new Student { FirstName = "Grace", LastName = "Hopper", Email = "grace@aurora.example" };

        var mod = new Module { Code = "CSC101", Title = "Intro to Computing", Credits = 15, ResponsibleStaffId = 5001 };

        var g1 = new SeminarGroup
        {
            Name = "A",
            Capacity = 2,
            Slot = new WeeklySlot(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(10, 0)),
            Module = mod
        };
        var g2 = new SeminarGroup
        {
            Name = "B",
            Capacity = 2,
            Slot = new WeeklySlot(DayOfWeek.Monday, new TimeOnly(10, 0), new TimeOnly(11, 0)),
            Module = mod
        };

        var item1 = new AssessmentItem { Module = mod, Name = "Coursework", Weight = 0.5 };
        var item2 = new AssessmentItem { Module = mod, Name = "Exam", Weight = 0.5 };

        item1.AddAttempt(s1.Id, new AssessmentAttempt(new DateTime(2025, 3, 1, 12, 0, 0, DateTimeKind.Utc), 60));
        item1.AddAttempt(s1.Id, new AssessmentAttempt(new DateTime(2025, 4, 1, 12, 0, 0, DateTimeKind.Utc), 70));
        item2.AddAttempt(s1.Id, new AssessmentAttempt(new DateTime(2025, 5, 1, 9, 0, 0, DateTimeKind.Utc), 50));

        s1.Modules.Add(mod);
        s2.Modules.Add(mod);
        s3.Modules.Add(mod);

        db.AddRange(s1, s2, s3, mod, g1, g2, item1, item2);
        await db.SaveChangesAsync();
    }
}
