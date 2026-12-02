using System;
using Password1.Core.Validation.Attributes;

namespace Password1.Requests.People;

/// <summary>
/// The inputs of the GetApiPeopleV1 operation.
/// </summary>
public sealed record GetApiPeopleV1Request
{
    /// <summary>
    /// A SCIM-style filter expression restricting the items returned. See the Filtering section of the introduction for the operators and syntax; the filterable fields are listed per resource.
    /// <para>
    /// <b>Filterable fields</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><b>string:</b> <c>aliases</c>, <c>costCenter</c>, <c>costCenterId</c>, <c>createdBy.email</c>, <c>createdBy.name</c>, <c>createdBy.userId</c>, <c>email</c>, <c>employeeId</c>, <c>firstName</c>, <c>id</c>, <c>jobTitle</c>, <c>lastModifiedBy.email</c>, <c>lastModifiedBy.name</c>, <c>lastModifiedBy.userId</c>, <c>lastName</c>, <c>location</c>, <c>locationCountryCode</c>, <c>locationId</c>, <c>locationTimezone</c>, <c>loginName</c>, <c>organizationalUnit</c>, <c>personType</c>, <c>personalAddress.city</c>, <c>personalAddress.countryCode</c>, <c>personalAddress.stateOrProvince</c>, <c>personalAddress.streetAddress1</c>, <c>personalAddress.streetAddress2</c>, <c>personalAddress.zipOrPostalCode</c>, <c>phoneNumber</c>, <c>status</c>, <c>teams[id]</c>, <c>teams[name]</c>, <c>timezone</c></description></item>
    ///   <item><description><b>date:</b> <c>createdDtm</c>, <c>lastModifiedDtm</c>, <c>leavingDate</c>, <c>startDate</c></description></item>
    ///   <item><description><b>custom fields:</b> <c>customFields.&lt;name&gt;</c></description></item>
    /// </list>
    /// <para>
    /// <b>Filter examples</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>email eq "john.doe@example.com"</c> — The person with this email address</description></item>
    ///   <item><description><c>firstName sw "Jan"</c> — People whose first name starts with "Jan"</description></item>
    ///   <item><description><c>teams[name eq "Developers"]</c> — People in the Developers team</description></item>
    ///   <item><description><c>not (leavingDate pr)</c> — People with no leaving date</description></item>
    ///   <item><description><c>status eq "Active" and lastModifiedDtm ge "2024-01-01"</c> — Active people modified on or after 1 Jan 2024</description></item>
    /// </list>
    /// </summary>
    public string? Filter { get; init; }

    /// <summary>
    /// Free-text search across the resource's displayable fields.
    /// </summary>
    public string? Q { get; init; }

    /// <summary>
    /// Only return items modified at or after this ISO-8601 timestamp.
    /// </summary>
    public DateTimeOffset? Since { get; init; }

    /// <summary>
    /// Only return items modified at or before this ISO-8601 timestamp.
    /// </summary>
    public DateTimeOffset? Until { get; init; }

    /// <summary>
    /// Opaque pagination cursor supplied by SaaS Manager via the <c>link</c> response header and the <c>next</c> field.
    /// </summary>
    public string? After { get; init; }

    /// <summary>
    /// Maximum number of items to return per page (default 100, maximum 1000).
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
