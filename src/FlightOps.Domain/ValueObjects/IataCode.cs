using System.Text.RegularExpressions;

namespace FlightOps.Domain.ValueObjects;

public sealed record IataCode
{
    private static readonly Regex Pattern = new("^[A-Z]{3}$", RegexOptions.Compiled);

    public string Value { get; }

    public IataCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("IATA code is required.", nameof(value));

        var normalized = value.Trim().ToUpperInvariant();
        if (!Pattern.IsMatch(normalized))
            throw new ArgumentException($"IATA code must be 3 uppercase letters. Got: '{value}'.", nameof(value));

        Value = normalized;
    }

    public override string ToString() => Value;

    public static implicit operator string(IataCode code) => code.Value;
}