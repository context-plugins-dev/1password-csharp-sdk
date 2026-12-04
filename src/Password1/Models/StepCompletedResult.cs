using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

public record StepCompletedResult
{
    /// <summary>
    /// When the step completed (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dtm")]
    public DateTimeOffset? Dtm { get; init; }

    /// <summary>
    /// The IDs of the steps that run next.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextStepIds")]
    public IReadOnlyList<string>? NextStepIds { get; init; }

    /// <summary>
    /// The run context after the step completed, if the step changed it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newContext")]
    public FlowItemScope? NewContext { get; init; }

    public virtual bool Equals(StepCompletedResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Dtm.ValueEquals(other.Dtm)
            && NextStepIds.ValueEquals(other.NextStepIds)
            && NewContext.ValueEquals(other.NewContext);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Dtm);
        hash.AddValue(NextStepIds);
        hash.AddValue(NewContext);

        return hash.ToHashCode();
    }
}
