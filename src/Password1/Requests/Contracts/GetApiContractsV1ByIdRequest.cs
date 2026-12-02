namespace Password1.Requests.Contracts;

/// <summary>
/// The inputs of the GetApiContractsV1ById operation.
/// </summary>
public sealed record GetApiContractsV1ByIdRequest
{
    /// <summary>
    /// The contract's SaaS Manager ID, or the external ID you assigned when importing it.
    /// </summary>
    public required string Id { get; init; }
}
