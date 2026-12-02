using System;
using Password1.Core.Validation.Attributes;

namespace Password1.Requests.Devices;

/// <summary>
/// The inputs of the GetApiAssetsV1 operation.
/// </summary>
public sealed record GetApiAssetsV1Request
{
    /// <summary>
    /// A SCIM-style filter expression restricting the items returned. See the Filtering section of the introduction for the operators and syntax; the filterable fields are listed per resource.
    /// <para>
    /// <b>Filterable fields</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><b>string:</b> <c>assetTag</c>, <c>assignedTo.email</c>, <c>assignedTo.name</c>, <c>assignedTo.userId</c>, <c>assignedToEmail</c>, <c>createdBy.email</c>, <c>createdBy.name</c>, <c>createdBy.userId</c>, <c>description</c>, <c>deviceName</c>, <c>hardwareVendor</c>, <c>id</c>, <c>lastModifiedBy.email</c>, <c>lastModifiedBy.name</c>, <c>lastModifiedBy.userId</c>, <c>location.countryCode</c>, <c>location.id</c>, <c>location.name</c>, <c>locationName</c>, <c>modelName</c>, <c>netPriceCurrency</c>, <c>notes</c>, <c>osVersion</c>, <c>platform</c>, <c>serialNumber</c>, <c>status</c>, <c>supplier</c></description></item>
    ///   <item><description><b>number:</b> <c>netPrice</c></description></item>
    ///   <item><description><b>date:</b> <c>createdDtm</c>, <c>disposalDate</c>, <c>enrolledDtm</c>, <c>lastModifiedDtm</c>, <c>lastSyncDtm</c>, <c>lifespanExpirationDate</c>, <c>purchasedDate</c>, <c>warrantyExpirationDate</c></description></item>
    ///   <item><description><b>boolean:</b> <c>deleted</c>, <c>isEncrypted</c></description></item>
    ///   <item><description><b>custom fields:</b> <c>customFields.&lt;name&gt;</c></description></item>
    /// </list>
    /// <para>
    /// <b>Filter examples</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>hardwareVendor co "Dell"</c> — Devices whose vendor contains "Dell", e.g. "Dell Inc.", "Dell Boomi"</description></item>
    ///   <item><description><c>status eq "Deployed"</c> — Deployed devices</description></item>
    ///   <item><description><c>customFields.memoryGb gt 12</c> — Devices where the custom field "memoryGb" is greater than 12</description></item>
    ///   <item><description><c>not (lastSyncDtm pr)</c> — Devices with no last sync date</description></item>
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
