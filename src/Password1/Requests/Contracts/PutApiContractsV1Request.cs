using Password1.Models;

namespace Password1.Requests.Contracts;

/// <summary>
/// The inputs of the PutApiContractsV1 operation.
/// </summary>
public sealed record PutApiContractsV1Request
{
    public required Contract Body { get; init; }
}
