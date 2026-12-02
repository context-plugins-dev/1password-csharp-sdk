namespace Password1.Requests.Contracts;

/// <summary>
/// The inputs of the DeleteApiContractsV1ById operation.
/// </summary>
public sealed record DeleteApiContractsV1ByIdRequest
{
    /// <summary>
    /// The contract's SaaS Manager ID, or the external ID you assigned when importing it.
    /// </summary>
    public required string Id { get; init; }
}
