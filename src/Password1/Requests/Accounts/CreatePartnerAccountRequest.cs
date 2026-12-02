using Password1.Models;

namespace Password1.Requests.Accounts;

/// <summary>
/// The inputs of the CreatePartnerAccount operation.
/// </summary>
public sealed record CreatePartnerAccountRequest
{
    public required CreateAccountRequest Body { get; init; }
}
