using System.ComponentModel.DataAnnotations;
using Password1.Models;

namespace Password1.Requests.Accounts;

/// <summary>
/// The inputs of the UpdatePartnerAccount operation.
/// </summary>
public sealed record UpdatePartnerAccountRequest
{
    /// <summary>
    /// The unique identifier for the customer's billing account, supplied by the partner. Can be up to 200 characters long with alphanumeric characters (A-Z, a-z, 0-9), hyphens, and periods.
    /// </summary>
    [MaxLength(200)]
    [RegularExpression("^[A-Za-z0-9.\\-]+$")]
    public required string AccountUid { get; init; }

    public required UpdateAccountRequest Body { get; init; }
}
