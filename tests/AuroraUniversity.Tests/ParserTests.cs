using AuroraUniversity.Application.Parsing;
using FluentAssertions;
using Xunit;

public class ParserTests
{
    [Fact]
    public void Parses_Valid_Code()
    {
        var p = new UniversityCodeParser();
        // We'll construct a valid code by computing CC
        var raw = "AU-MOD-20251-CSC-0001-00";
        var cc = p.ComputeChecksum(raw).ToString("00");  // Compute valid checksum
        var id = $"AU-MOD-20251-CSC-0001-{cc}";          // Build full valid identifier

        var parsed = p.Parse(id);

        parsed.Type.Should().Be("MOD");
        parsed.Year.Should().Be(2025);
        parsed.Term.Should().Be(1);
        parsed.Code.Should().Be("CSC");
        parsed.Serial.Should().Be(1);
        parsed.Checksum.Should().Be(int.Parse(cc));
    }

    [Theory]
    [InlineData("AU-XXX-20251-CSC-0001-00", "TYPE must be STU, MOD, or STF.")]              // Invalid TYPE
    [InlineData("AU-MOD-2025-CSC-0001-00", "YEARTERM '2025' must be 5 characters (YYYYT).")] // Too short
    [InlineData("AU-MOD-20A51-CSC-0001-00", "YEAR must be 4 digits between 1900 and 2100.")] // Invalid year
    [InlineData("AU-MOD-20254-CSC-0001-00", "TERM must be 1..3.")]                           // Invalid term
    [InlineData("AU-MOD-20251-C$C-0001-00", "CODE must be 3-6 uppercase letters.")]          // Invalid code chars
    [InlineData("AU-MOD-20251-CSC-000X-00", "NNNN must be a 4-digit serial.")]               // Invalid serial
    [InlineData("AU-MOD-20251-CSC-0001-0A", "CC must be a 2-digit checksum.")]               // Invalid checksum
    public void Parser_Shows_Clear_Errors(string id, string expectedMessage)
    {
        var p = new UniversityCodeParser();

        var act = () => p.Parse(id);

        act.Should().Throw<FormatException>().WithMessage(expectedMessage);
    }

    [Fact]
    public void Parser_Checksum_Mismatch()
    {
        var p = new UniversityCodeParser();
        var id = "AU-STU-20251-ABC-0001-00"; // Invalid checksum on purpose

        var act = () => p.Parse(id);

        act.Should().Throw<FormatException>().WithMessage("Checksum mismatch.");
    }
}
