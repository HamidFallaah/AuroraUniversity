using AuroraUniversity.Domain.Entities;

namespace AuroraUniversity.Application.Progression;

public sealed class ProgressionService
{
    public sealed record TermResult(double Average, DateTime MinDateUtc, DateTime MaxDateUtc, string Decision);

    public TermResult CalculateForStudent(Module[] modules, long studentId)
    {
        if (modules.Length == 0) throw new ArgumentException("No modules provided.");

        double weightedSum = 0;
        int totalCredits = 0;
        DateTime minDate = DateTime.MaxValue, maxDate = DateTime.MinValue;

        foreach (var m in modules)
        {
            if (m.AssessmentItems.Count == 0) continue;

            double moduleMark = 0;
            double weightTotal = 0;

            foreach (var item in m.AssessmentItems)
            {
                var best = item.BestAttemptFor(studentId);
                if (best is null) continue;
                moduleMark += best.Score * item.Weight;
                weightTotal += item.Weight;

                foreach (var a in item.AllAttempts())
                {
                    if (a.DateUtc < minDate) minDate = a.DateUtc;
                    if (a.DateUtc > maxDate) maxDate = a.DateUtc;
                }
            }

            if (weightTotal == 0) continue;
            var normalized = moduleMark / weightTotal; // if weights don't sum to 1
            weightedSum += normalized * m.Credits;
            totalCredits += m.Credits;
        }

        if (totalCredits == 0) throw new InvalidOperationException("No marks found.");

        var avg = Math.Round(weightedSum / totalCredits, 1, MidpointRounding.AwayFromZero);
        var decision = avg >= 40.0 ? "Pass" : "Refer";
        return new(avg, DateTime.SpecifyKind(minDate, DateTimeKind.Utc), DateTime.SpecifyKind(maxDate, DateTimeKind.Utc), decision);
    }
}
