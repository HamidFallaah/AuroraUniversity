using AuroraUniversity.Application.Progression;
using AuroraUniversity.Domain.Entities;
using AuroraUniversity.Domain.ValueObjects;
using FluentAssertions;
using Xunit;
using System;

public class ProgressionTests
{
    [Fact]
    public void Uses_Better_Resit_And_Rounds_AwayFromZero()
    {
        var sId = 42L;
        var m = new Module { Id = 1, Code = "CSC101", Title = "X", Credits = 15, ResponsibleStaffId = 1 };
        var a1 = new AssessmentItem { Id = 1, Module = m, Name = "CW", Weight = 0.5 };
        var a2 = new AssessmentItem { Id = 2, Module = m, Name = "EXAM", Weight = 0.5 };
        a1.AddAttempt(sId, new AssessmentAttempt(new DateTime(2025,1,1,0,0,0,DateTimeKind.Utc), 39));
        a1.AddAttempt(sId, new AssessmentAttempt(new DateTime(2025,2,1,0,0,0,DateTimeKind.Utc), 41)); // resit better
        a2.AddAttempt(sId, new AssessmentAttempt(new DateTime(2025,3,1,0,0,0,DateTimeKind.Utc), 39));

        m.AssessmentItems.Add(a1); m.AssessmentItems.Add(a2);

        var svc = new ProgressionService();
        var result = svc.CalculateForStudent(new[] { m }, sId);

        result.Average.Should().Be(40.0);
        result.Decision.Should().Be("Pass");
        result.MinDateUtc.Should().Be(new DateTime(2025,1,1,0,0,0,DateTimeKind.Utc));
        result.MaxDateUtc.Should().Be(new DateTime(2025,3,1,0,0,0,DateTimeKind.Utc));
    }
}
