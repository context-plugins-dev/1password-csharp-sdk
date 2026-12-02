using System;
using Password1.Core.Validation.Attributes;

namespace Password1.Requests.Contracts;

/// <summary>
/// The inputs of the GetApiContractsV1 operation.
/// </summary>
public sealed record GetApiContractsV1Request
{
    /// <summary>
    /// A SCIM-style filter expression restricting the items returned. See the Filtering section of the introduction for the operators and syntax; the filterable fields are listed per resource.
    /// <para>
    /// <b>Filterable fields</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><b>string:</b> <c>createdBy.email</c>, <c>createdBy.name</c>, <c>createdBy.userId</c>, <c>documents[description]</c>, <c>documents[id]</c>, <c>documents[linkUrl]</c>, <c>externalId</c>, <c>id</c>, <c>lastModifiedBy.email</c>, <c>lastModifiedBy.name</c>, <c>lastModifiedBy.userId</c>, <c>lineItems[currency]</c>, <c>lineItems[description]</c>, <c>lineItems[externalId]</c>, <c>lineItems[id]</c>, <c>lineItems[notes]</c>, <c>notes</c>, <c>paymentMethod</c>, <c>type</c>, <c>vendorName</c></description></item>
    ///   <item><description><b>number:</b> <c>lineItems[amount]</c>, <c>lineItems[unitCount]</c>, <c>terminationNoticeDays</c></description></item>
    ///   <item><description><b>date:</b> <c>agreementDate</c>, <c>createdDtm</c>, <c>lastModifiedDtm</c>, <c>lineItems[endDate]</c>, <c>lineItems[startDate]</c>, <c>renewalDate</c>, <c>startDate</c></description></item>
    ///   <item><description><b>boolean:</b> <c>deleted</c>, <c>isAutomaticRenewal</c></description></item>
    /// </list>
    /// <para>
    ///
    /// <b>Filter examples</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>vendorName eq "Agilebits Inc"</c> — Contracts whose vendor is "Agilebits Inc"</description></item>
    ///   <item><description><c>vendorName sw "Micros"</c> — Contracts with vendors starting with "Micros", e.g. "Microsoft"</description></item>
    ///   <item><description><c>lineItems[unitCount gt 100]</c> — Contracts with a line item of more than 100 units</description></item>
    ///   <item><description><c>isAutomaticRenewal eq true</c> — Contracts that automatically renew</description></item>
    ///   <item><description><c>agreementDate ge "2021-06-01"</c> — Contracts with agreement dates on or after 1 Jun 2021</description></item>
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
