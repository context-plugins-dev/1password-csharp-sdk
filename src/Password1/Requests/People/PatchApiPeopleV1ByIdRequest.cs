using Password1.Models;

namespace Password1.Requests.People;

/// <summary>
/// The inputs of the PatchApiPeopleV1ById operation.
/// </summary>
public sealed record PatchApiPeopleV1ByIdRequest
{
    /// <summary>
    /// The person's SaaS Manager ID (UUID) or an email address.
    /// </summary>
    public required string Id { get; init; }

    public PersonPatch? Body { get; init; }
}
