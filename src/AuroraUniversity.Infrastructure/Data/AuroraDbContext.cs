using AuroraUniversity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AuroraUniversity.Infrastructure.Data;

public class AuroraDbContext : DbContext
{
    public AuroraDbContext(DbContextOptions<AuroraDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<SeminarGroup> SeminarGroups => Set<SeminarGroup>();
    public DbSet<AssessmentItem> AssessmentItems => Set<AssessmentItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // TimeOnly <-> TimeSpan converter (portable)
        var timeOnlyConverter = new ValueConverter<TimeOnly, TimeSpan>(
            v => v.ToTimeSpan(),
            v => TimeOnly.FromTimeSpan(v));

        // Map WeeklySlot as a complex (value) property
        modelBuilder.Entity<SeminarGroup>().ComplexProperty(g => g.Slot, c =>
        {
            c.Property(p => p.Day).HasConversion<int>();          // enum as int
            c.Property(p => p.Start).HasConversion(timeOnlyConverter);
            c.Property(p => p.End).HasConversion(timeOnlyConverter);
        });

        // Many-to-many Student <-> Module
        modelBuilder.Entity<Student>()
            .HasMany(s => s.Modules)
            .WithMany(m => m.Students);

        // Module -> SeminarGroups
        modelBuilder.Entity<SeminarGroup>()
            .HasOne(g => g.Module)
            .WithMany(m => m.SeminarGroups)
            .HasForeignKey(g => g.ModuleId);

        // Module -> AssessmentItems
        modelBuilder.Entity<AssessmentItem>()
            .HasOne(a => a.Module)
            .WithMany(m => m.AssessmentItems)
            .HasForeignKey(a => a.ModuleId);

        // Keep attempts out of EF persistence for this exercise
        modelBuilder.Entity<AssessmentItem>().Ignore(a => a.Attempts);
    }
}
