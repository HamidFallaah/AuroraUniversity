using AuroraUniversity.Application.Scheduling;
using AuroraUniversity.Domain.Entities;
using AuroraUniversity.Domain.ValueObjects;
using FluentAssertions;
using Xunit;
using System.Collections.Generic;
using System.Linq;

public class SeminarAllocatorTests
{
    [Fact]
    public void Allocates_Without_Clashes_And_Respects_Capacity()
    {
        var module = new Module { Id = 1, Code = "CSC101", Title = "X", Credits = 15, ResponsibleStaffId = 1 };
        var g1 = new SeminarGroup { Id = 1, Name = "A", Capacity = 1, Slot = new WeeklySlot(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(10, 0)), Module = module };
        var g2 = new SeminarGroup { Id = 2, Name = "B", Capacity = 1, Slot = new WeeklySlot(DayOfWeek.Monday, new TimeOnly(10, 0), new TimeOnly(11, 0)), Module = module };
        module.SeminarGroups.Add(g1); module.SeminarGroups.Add(g2);

        var s1 = new Student { Id = 1, FirstName = "A", LastName = "A" };
        var s2 = new Student { Id = 2, FirstName = "B", LastName = "B" };

        var other = new Dictionary<long, List<WeeklySlot>>
    {
        // Clash with g1 only; boundary with g2 is OK
        { 1, new(){ new WeeklySlot(DayOfWeek.Monday, new TimeOnly(9,0), new TimeOnly(10,0)) } },
        { 2, new() }
    };

        var allocator = new SeminarAllocator();
        var (assign, unplaced) = allocator.Allocate(module, new[] { s1, s2 }, other);

        assign[g1].Should().ContainSingle(x => x.Id == 2); // s2 → g1
        assign[g2].Should().ContainSingle(x => x.Id == 1); // s1 → g2 (no clash at boundary)
        unplaced.Should().BeEmpty();

        assign.Values.Sum(v => v.Count).Should().Be(2);
    }


    [Fact]
    public void Leaves_Unplaced_When_No_Capacity()
    {
        var module = new Module { Id = 1, Code = "CSC101", Title = "X", Credits = 15, ResponsibleStaffId = 1 };
        var g1 = new SeminarGroup { Id = 1, Name = "A", Capacity = 1, Slot = new WeeklySlot(DayOfWeek.Monday, new TimeOnly(9,0), new TimeOnly(10,0)), Module = module };
        module.SeminarGroups.Add(g1);

        var s1 = new Student { Id = 1, FirstName = "A", LastName = "A" };
        var s2 = new Student { Id = 2, FirstName = "B", LastName = "B" };

        var allocator = new SeminarAllocator();
        var (assign, unplaced) = allocator.Allocate(module, new[] { s1, s2 }, new Dictionary<long, List<WeeklySlot>>());

        assign[g1].Should().HaveCount(1);
        unplaced.Should().ContainSingle(x => x.Id == 2);
    }
}
