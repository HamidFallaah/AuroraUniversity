using AuroraUniversity.Domain.ValueObjects;

namespace AuroraUniversity.Domain.Entities;

public class AssessmentItem
{
    public long Id { get; set; }
    public long ModuleId { get; set; }
    public Module? Module { get; set; }

    public required string Name { get; set; }
    public double Weight { get; set; } // 0..1

    // Attempts keyed by StudentId
    private readonly Dictionary<long, List<AssessmentAttempt>> _attempts = new();
    public IReadOnlyDictionary<long, IReadOnlyList<AssessmentAttempt>> Attempts =>
        _attempts.ToDictionary(kv => kv.Key, kv => (IReadOnlyList<AssessmentAttempt>)kv.Value.AsReadOnly());

    public void AddAttempt(long studentId, AssessmentAttempt attempt)
    {
        if (Weight is < 0 or > 1) throw new InvalidOperationException("Weight must be 0..1.");
        if (!_attempts.TryGetValue(studentId, out var list))
            _attempts[studentId] = list = new();
        list.Add(attempt);
    }

    public AssessmentAttempt? BestAttemptFor(long studentId)
    {
        if (!_attempts.TryGetValue(studentId, out var list) || list.Count == 0) return null;
        return list.MaxBy(a => a.Score);
    }

    public IEnumerable<AssessmentAttempt> AllAttempts() => _attempts.Values.SelectMany(x => x);
}
