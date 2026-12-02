using Password1.Models;

namespace Password1.Requests.People;

/// <summary>
/// The inputs of the PutApiPeopleV1ById operation.
/// </summary>
public sealed record PutApiPeopleV1ByIdRequest
{
    /// <summary>
    /// Optional SaaS Manager person ID (UUID) to replace. If omitted a new person is created.
    /// </summary>
    public required string Id { get; init; }

    public PersonPut? Body { get; init; }
}
