namespace AuroraUniversity.Domain.ValueObjects;

public sealed class AssessmentAttempt
{
    public DateTime DateUtc { get; }
    public int Score { get; }

    public AssessmentAttempt(DateTime dateUtc, int score)
    {
        if (score is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(score), "Score must be 0..100.");
        DateUtc = DateTime.SpecifyKind(dateUtc, DateTimeKind.Utc);
        Score = score;
    }
}
