using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

public record Workflow
{
    /// <summary>
    /// The workflow's unique ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The workflow's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The workflow's description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Whether the workflow is enabled and can run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The user who created the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public UserInfoFlow? CreatedBy { get; init; }

    /// <summary>
    /// When the workflow was created (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDtm")]
    public DateTimeOffset? CreatedDtm { get; init; }

    /// <summary>
    /// Whether the workflow has been deleted. Deleted workflows are excluded unless the filter references this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleted")]
    public bool? Deleted { get; init; }

    /// <summary>
    /// The user who last modified the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedBy")]
    public UserInfoFlow? LastModifiedBy { get; init; }

    /// <summary>
    /// When the workflow was last modified (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDtm")]
    public DateTimeOffset? LastModifiedDtm { get; init; }

    /// <summary>
    /// The trigger that starts the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger")]
    public WorkflowStep? Trigger { get; init; }

    /// <summary>
    /// The steps that make up the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("steps")]
    public IReadOnlyList<WorkflowStep>? Steps { get; init; }

    public virtual bool Equals(Workflow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Enabled.ValueEquals(other.Enabled)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedDtm.ValueEquals(other.CreatedDtm)
            && Deleted.ValueEquals(other.Deleted)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && LastModifiedDtm.ValueEquals(other.LastModifiedDtm)
            && Trigger.ValueEquals(other.Trigger)
            && Steps.ValueEquals(other.Steps);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Enabled);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedDtm);
        hash.AddValue(Deleted);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(LastModifiedDtm);
        hash.AddValue(Trigger);
        hash.AddValue(Steps);

        return hash.ToHashCode();
    }
}
