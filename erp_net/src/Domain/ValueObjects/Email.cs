using System.Text.RegularExpressions;

namespace erp_net.Domain.ValueObjects;

public class Email : IEquatable<Email>
{
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email is required.", nameof(value));

        if (!EmailRegex.IsMatch(value))
            throw new ArgumentException("Email format is not valid.", nameof(value));
        
        Value = value;
    }
    
    public string Value { get; }
    
    public bool Equals(Email? other)
    {
        if (other is null) return false;
        return Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);
    }
}