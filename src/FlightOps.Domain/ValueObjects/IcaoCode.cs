using System.Text.RegularExpressions;

namespace FlightOps.Domain.ValueObjects;

public sealed record IcaoCode
{
    private static readonly Regex Pattern = new("^[A-Z]{4}$", RegexOptions.Compiled);

    public string Value { get; }

    public IcaoCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("ICAO code is required.", nameof(value));

        var normalized = value.Trim().ToUpperInvariant();
        if (!Pattern.IsMatch(normalized))
            throw new ArgumentException($"ICAO code must be 4 uppercase letters. Got: '{value}'.", nameof(value));

        Value = normalized;
    }

    public override string ToString() => Value;

    public static implicit operator string(IcaoCode code) => code.Value;
}
