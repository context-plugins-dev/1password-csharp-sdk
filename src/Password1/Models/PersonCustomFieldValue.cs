using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

public record PersonCustomFieldValue
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberValue")]
    public double? NumberValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optionValue")]
    public IReadOnlyList<string>? OptionValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textValue")]
    public string? TextValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateValue")]
    public DateTimeOffset? DateValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkValue")]
    public PersonLinkValue? LinkValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personValue")]
    public PersonPersonValue? PersonValue { get; init; }

    public virtual bool Equals(PersonCustomFieldValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NumberValue.ValueEquals(other.NumberValue)
            && OptionValue.ValueEquals(other.OptionValue)
            && TextValue.ValueEquals(other.TextValue)
            && DateValue.ValueEquals(other.DateValue)
            && LinkValue.ValueEquals(other.LinkValue)
            && PersonValue.ValueEquals(other.PersonValue);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NumberValue);
        hash.AddValue(OptionValue);
        hash.AddValue(TextValue);
        hash.AddValue(DateValue);
        hash.AddValue(LinkValue);
        hash.AddValue(PersonValue);

        return hash.ToHashCode();
    }
}
