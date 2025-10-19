using System;
using System.Linq;
using System.Text;

namespace AuroraUniversity.Application.Parsing;

public sealed class UniversityCodeParser
{
    public sealed record Parsed(string Raw, string Type, int Year, int Term, string Code, int Serial, int Checksum);

    public Parsed Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentNullException(nameof(input), "Input cannot be null or empty.");

        var raw = input.Trim().ToUpperInvariant();
        var parts = raw.Split('-', StringSplitOptions.RemoveEmptyEntries);

        ValidateParts(parts);

        var type = ValidateType(parts[1]);
        var (year, term) = ValidateYearAndTerm(parts[2]);
        var code = ValidateCode(parts[3]);
        var serial = ValidateSerial(parts[4]);
        var checksum = ValidateChecksum(parts[5]);

        // Reconstruct identifier WITHOUT the checksum part for validation
        var withoutChecksum = $"AU-{type}-{year}{term}-{code}-{serial:D4}";
        var expectedChecksum = ComputeChecksum(withoutChecksum);

        if (checksum != expectedChecksum)
            throw new FormatException("Checksum mismatch.");

        return new Parsed(raw, type, year, term, code, serial, checksum);
    }

    private void ValidateParts(string[] parts)
    {
        if (parts.Length != 6)
            throw new FormatException("Identifier must have 5 hyphens and 6 parts.");

        if (parts[0] != "AU")
            throw new FormatException("Must start with 'AU'.");
    }

    private string ValidateType(string type)
    {
        if (type is not ("STU" or "MOD" or "STF"))
            throw new FormatException("TYPE must be STU, MOD, or STF.");

        return type;
    }

    private (int Year, int Term) ValidateYearAndTerm(string yearTerm)
    {
        if (yearTerm.Length != 5)
            throw new FormatException($"YEARTERM '{yearTerm}' must be 5 characters (YYYYT).");

        if (!int.TryParse(yearTerm.Substring(0, 4), out var year) || year < 1900 || year > 2100)
            throw new FormatException("YEAR must be 4 digits between 1900 and 2100.");

        if (!int.TryParse(yearTerm.Substring(4, 1), out var term) || term < 1 || term > 3)
            throw new FormatException("TERM must be 1..3.");

        return (year, term);
    }

    private string ValidateCode(string code)
    {
        if (code.Length is < 3 or > 6 || code.Any(c => c < 'A' || c > 'Z'))
            throw new FormatException("CODE must be 3-6 uppercase letters.");

        return code;
    }

    private int ValidateSerial(string serial)
    {
        if (!int.TryParse(serial, out var nnnn) || serial.Length != 4)
            throw new FormatException("NNNN must be a 4-digit serial.");

        return nnnn;
    }

    private int ValidateChecksum(string checksum)
    {
        if (!int.TryParse(checksum, out var cc) || checksum.Length != 2)
            throw new FormatException("CC must be a 2-digit checksum.");

        return cc;
    }

    // Computes checksum on data portion only (e.g., "AU-STU-20251-CSC-1234")
    public int ComputeChecksum(string rawDataWithoutChecksum)
    {
        var clean = rawDataWithoutChecksum.Replace("-", "", StringComparison.Ordinal);
        var sb = new StringBuilder();

        foreach (var ch in clean)
        {
            if (char.IsDigit(ch))
                sb.Append(ch);
            else if (ch >= 'A' && ch <= 'Z')
                sb.Append((ch - 'A' + 10).ToString());
            else
                throw new FormatException("Invalid character in identifier.");
        }

        int sum = 0;
        foreach (var digit in sb.ToString())
            sum += digit - '0';

        return sum % 97;
    }
}