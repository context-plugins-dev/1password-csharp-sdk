using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

public record ScimPatchOp
{
    /// <summary>
    /// The patch operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("op")]
    public OpSaaSManagerScimApi? Op { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public JsonElement? Value { get; init; }

    public virtual bool Equals(ScimPatchOp? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Op.ValueEquals(other.Op)
            && Path.ValueEquals(other.Path)
            && Value.ValueEquals(other.Value);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Op);
        hash.AddValue(Path);
        hash.AddValue(Value);

        return hash.ToHashCode();
    }
}
