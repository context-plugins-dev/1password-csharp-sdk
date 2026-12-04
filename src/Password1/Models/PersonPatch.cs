using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// Selected person fields to update. Omitted fields are left unchanged; fields set to null are cleared.
/// </summary>
public record PersonPatch
{
    /// <summary>
    /// First name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// Last name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// Primary email address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>
    /// Additional email addresses linked to this person
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aliases")]
    public IReadOnlyList<string>? Aliases { get; init; }

    /// <summary>
    /// Employee ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("employeeId")]
    public string? EmployeeId { get; init; }

    /// <summary>
    /// A free-text employee type (e.g. full-time, part-time). Distinct from personType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("employeeType")]
    public string? EmployeeType { get; init; }

    /// <summary>
    /// Classifies the person: Employee, Contractor, ServiceAccount or External. Distinct from the free-text employeeType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personType")]
    public PersonType? PersonType { get; init; }

    /// <summary>
    /// Job title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTitle")]
    public string? JobTitle { get; init; }

    /// <summary>
    /// A description of the person's location. A matching location is found or created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    /// <summary>
    /// Cost center. A matching cost center is found or created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("costCenter")]
    public string? CostCenter { get; init; }

    /// <summary>
    /// (ISO format) Date the person joined the organization. Pass null to clear.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// (ISO format) Date the person left, or is due to leave, the organization. Pass null to clear.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leavingDate")]
    public DateTimeOffset? LeavingDate { get; init; }

    /// <summary>
    /// The person's login name on the local domain, used by the Browser Extension Helper.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loginName")]
    public string? LoginName { get; init; }

    /// <summary>
    /// Replace the person's team memberships by team ID. Mutually exclusive with teams.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("teamIds")]
    public IReadOnlyList<string>? TeamIds { get; init; }

    /// <summary>
    /// Replace the person's team memberships by team (ID or name). Mutually exclusive with teamIds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("teams")]
    public IReadOnlyList<Team>? Teams { get; init; }

    /// <summary>
    /// Set the line manager by email address. Mutually exclusive with lineManagerId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineManagerEmail")]
    public string? LineManagerEmail { get; init; }

    /// <summary>
    /// Set the line manager by SaaS Manager person ID. Mutually exclusive with lineManagerEmail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineManagerId")]
    public string? LineManagerId { get; init; }

    public virtual bool Equals(PersonPatch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Email.ValueEquals(other.Email)
            && Aliases.ValueEquals(other.Aliases)
            && EmployeeId.ValueEquals(other.EmployeeId)
            && EmployeeType.ValueEquals(other.EmployeeType)
            && PersonType.ValueEquals(other.PersonType)
            && JobTitle.ValueEquals(other.JobTitle)
            && Location.ValueEquals(other.Location)
            && CostCenter.ValueEquals(other.CostCenter)
            && StartDate.ValueEquals(other.StartDate)
            && LeavingDate.ValueEquals(other.LeavingDate)
            && LoginName.ValueEquals(other.LoginName)
            && TeamIds.ValueEquals(other.TeamIds)
            && Teams.ValueEquals(other.Teams)
            && LineManagerEmail.ValueEquals(other.LineManagerEmail)
            && LineManagerId.ValueEquals(other.LineManagerId);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Email);
        hash.AddValue(Aliases);
        hash.AddValue(EmployeeId);
        hash.AddValue(EmployeeType);
        hash.AddValue(PersonType);
        hash.AddValue(JobTitle);
        hash.AddValue(Location);
        hash.AddValue(CostCenter);
        hash.AddValue(StartDate);
        hash.AddValue(LeavingDate);
        hash.AddValue(LoginName);
        hash.AddValue(TeamIds);
        hash.AddValue(Teams);
        hash.AddValue(LineManagerEmail);
        hash.AddValue(LineManagerId);

        return hash.ToHashCode();
    }
}
