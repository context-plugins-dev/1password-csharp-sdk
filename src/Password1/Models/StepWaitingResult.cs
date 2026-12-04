using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

public record StepWaitingResult
{
    /// <summary>
    /// When the step started waiting (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dtm")]
    public DateTimeOffset? Dtm { get; init; }

    /// <summary>
    /// If the step is waiting on a timer, when it will resume (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("until")]
    public DateTimeOffset? Until { get; init; }

    /// <summary>
    /// The signals that can be fired on this step to make the run continue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<StepWaitingAction>? Actions { get; init; }

    public virtual bool Equals(StepWaitingResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Dtm.ValueEquals(other.Dtm)
            && Until.ValueEquals(other.Until)
            && Actions.ValueEquals(other.Actions);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Dtm);
        hash.AddValue(Until);
        hash.AddValue(Actions);

        return hash.ToHashCode();
    }
}
