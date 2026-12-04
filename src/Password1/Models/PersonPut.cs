using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// The details used to create or replace a person
/// </summary>
public record PersonPut
{
    /// <summary>
    /// The person's SaaS Manager ID. May be supplied here instead of in the route; must match the route id if both are given.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Team memberships by team ID. Mutually exclusive with teams.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("teamIds")]
    public IReadOnlyList<string>? TeamIds { get; init; }

    /// <summary>
    /// Set the line manager by email address. Mutually exclusive with lineManager and lineManagerId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineManagerEmail")]
    public string? LineManagerEmail { get; init; }

    /// <summary>
    /// Set the line manager by SaaS Manager person ID. Mutually exclusive with lineManager and lineManagerEmail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineManagerId")]
    public string? LineManagerId { get; init; }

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
    /// Email addresses linked to this person
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aliases")]
    public IReadOnlyList<string>? Aliases { get; init; }

    /// <summary>
    /// The user's logon name (from integrations)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userName")]
    public string? UserName { get; init; }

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
    /// Job title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTitle")]
    public string? JobTitle { get; init; }

    /// <summary>
    /// The location's unique identifier (derived from location)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locationId")]
    public string? LocationId { get; init; }

    /// <summary>
    /// A description of the user's location. A matching location is found or created when set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    /// <summary>
    /// The user's country (derived from location)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locationCountryCode")]
    public string? LocationCountryCode { get; init; }

    /// <summary>
    /// The IANA time zone name of the user's location, e.g. <c>America/New_York</c> (derived from location)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locationTimezone")]
    public string? LocationTimezone { get; init; }

    /// <summary>
    /// The ID of the cost center (derived from costCenter)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("costCenterId")]
    public string? CostCenterId { get; init; }

    /// <summary>
    /// Cost center. A matching cost center is found or created when set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("costCenter")]
    public string? CostCenter { get; init; }

    /// <summary>
    /// The organizational unit, sourced from directory integrations (e.g. Google Workspace, Active Directory).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationalUnit")]
    public string? OrganizationalUnit { get; init; }

    /// <summary>
    /// The person's login name on the local domain. Used in conjunction with the SaaS Manager Browser Extension Helper to determine the identity of the logged in user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loginName")]
    public string? LoginName { get; init; }

    /// <summary>
    /// The person's IANA time zone name, e.g. <c>America/New_York</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// Employee ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("employeeId")]
    public string? EmployeeId { get; init; }

    /// <summary>
    /// Phone number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phoneNumber")]
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// Status (new, terminated, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public PersonStatus? Status { get; init; }

    /// <summary>
    /// Home address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalAddress")]
    public AddressDetails? PersonalAddress { get; init; }

    /// <summary>
    /// The person's line manager. On input, set it by the line manager's id or email (other fields are ignored); alternatively use lineManagerId or lineManagerEmail. These three forms are mutually exclusive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineManager")]
    public PersonInfo? LineManager { get; init; }

    /// <summary>
    /// The teams the person belongs to. When creating or replacing, supply teams by ID, or by name (a team is created if the name is not found); mutually exclusive with teamIds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("teams")]
    public IReadOnlyList<Team>? Teams { get; init; }

    /// <summary>
    /// Custom field values
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyDictionary<string, PersonCustomFieldValue>? CustomFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// (ISO format) Date that the person joined the organization. Passing null clears the date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// (ISO format) Date that the person left the organization or is due to lave. Passing null clears the date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leavingDate")]
    public DateTimeOffset? LeavingDate { get; init; }

    /// <summary>
    /// The user that created the person record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public UserInfo? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp for when the person record was created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDtm")]
    public DateTimeOffset? CreatedDtm { get; init; }

    /// <summary>
    /// The user that last modified the person record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedBy")]
    public UserInfo? LastModifiedBy { get; init; }

    /// <summary>
    /// The timestamp for when the person record was last modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDtm")]
    public DateTimeOffset? LastModifiedDtm { get; init; }

    public virtual bool Equals(PersonPut? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && TeamIds.ValueEquals(other.TeamIds)
            && LineManagerEmail.ValueEquals(other.LineManagerEmail)
            && LineManagerId.ValueEquals(other.LineManagerId)
            && EmployeeType.ValueEquals(other.EmployeeType)
            && PersonType.ValueEquals(other.PersonType)
            && Aliases.ValueEquals(other.Aliases)
            && UserName.ValueEquals(other.UserName)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Email.ValueEquals(other.Email)
            && JobTitle.ValueEquals(other.JobTitle)
            && LocationId.ValueEquals(other.LocationId)
            && Location.ValueEquals(other.Location)
            && LocationCountryCode.ValueEquals(other.LocationCountryCode)
            && LocationTimezone.ValueEquals(other.LocationTimezone)
            && CostCenterId.ValueEquals(other.CostCenterId)
            && CostCenter.ValueEquals(other.CostCenter)
            && OrganizationalUnit.ValueEquals(other.OrganizationalUnit)
            && LoginName.ValueEquals(other.LoginName)
            && Timezone.ValueEquals(other.Timezone)
            && EmployeeId.ValueEquals(other.EmployeeId)
            && PhoneNumber.ValueEquals(other.PhoneNumber)
            && Status.ValueEquals(other.Status)
            && PersonalAddress.ValueEquals(other.PersonalAddress)
            && LineManager.ValueEquals(other.LineManager)
            && Teams.ValueEquals(other.Teams)
            && CustomFields.ValueEquals(other.CustomFields)
            && StartDate.ValueEquals(other.StartDate)
            && LeavingDate.ValueEquals(other.LeavingDate)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedDtm.ValueEquals(other.CreatedDtm)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && LastModifiedDtm.ValueEquals(other.LastModifiedDtm);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(TeamIds);
        hash.AddValue(LineManagerEmail);
        hash.AddValue(LineManagerId);
        hash.AddValue(EmployeeType);
        hash.AddValue(PersonType);
        hash.AddValue(Aliases);
        hash.AddValue(UserName);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Email);
        hash.AddValue(JobTitle);
        hash.AddValue(LocationId);
        hash.AddValue(Location);
        hash.AddValue(LocationCountryCode);
        hash.AddValue(LocationTimezone);
        hash.AddValue(CostCenterId);
        hash.AddValue(CostCenter);
        hash.AddValue(OrganizationalUnit);
        hash.AddValue(LoginName);
        hash.AddValue(Timezone);
        hash.AddValue(EmployeeId);
        hash.AddValue(PhoneNumber);
        hash.AddValue(Status);
        hash.AddValue(PersonalAddress);
        hash.AddValue(LineManager);
        hash.AddValue(Teams);
        hash.AddValue(CustomFields);
        hash.AddValue(StartDate);
        hash.AddValue(LeavingDate);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedDtm);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(LastModifiedDtm);

        return hash.ToHashCode();
    }
}
