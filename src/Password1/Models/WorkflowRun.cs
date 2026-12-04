using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

public record WorkflowRun
{
    /// <summary>
    /// The run's unique ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The run's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The run's status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusSaaSManagerWorkflowsApi? Status { get; init; }

    /// <summary>
    /// The user who created (started) the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public UserInfoFlow? CreatedBy { get; init; }

    /// <summary>
    /// When the run was created (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDtm")]
    public DateTimeOffset? CreatedDtm { get; init; }

    /// <summary>
    /// Whether the run has been deleted. Deleted runs are excluded unless the filter references this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleted")]
    public bool? Deleted { get; init; }

    /// <summary>
    /// When the run was last modified (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDtm")]
    public DateTimeOffset? LastModifiedDtm { get; init; }

    /// <summary>
    /// The context (the people, applications, accounts, task and variables) the run operates on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("context")]
    public FlowItemScope? Context { get; init; }

    /// <summary>
    /// If the run is waiting, the time it is waiting until (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waitingUntilDtm")]
    public DateTimeOffset? WaitingUntilDtm { get; init; }

    /// <summary>
    /// The trigger step's state for this run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger")]
    public WorkflowRunStep? Trigger { get; init; }

    /// <summary>
    /// The state of each step in the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("steps")]
    public IReadOnlyList<WorkflowRunStep>? Steps { get; init; }

    public virtual bool Equals(WorkflowRun? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedDtm.ValueEquals(other.CreatedDtm)
            && Deleted.ValueEquals(other.Deleted)
            && LastModifiedDtm.ValueEquals(other.LastModifiedDtm)
            && Context.ValueEquals(other.Context)
            && WaitingUntilDtm.ValueEquals(other.WaitingUntilDtm)
            && Trigger.ValueEquals(other.Trigger)
            && Steps.ValueEquals(other.Steps);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedDtm);
        hash.AddValue(Deleted);
        hash.AddValue(LastModifiedDtm);
        hash.AddValue(Context);
        hash.AddValue(WaitingUntilDtm);
        hash.AddValue(Trigger);
        hash.AddValue(Steps);

        return hash.ToHashCode();
    }
}
