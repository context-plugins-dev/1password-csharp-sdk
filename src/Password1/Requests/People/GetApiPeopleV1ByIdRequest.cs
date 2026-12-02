namespace Password1.Requests.People;

/// <summary>
/// The inputs of the GetApiPeopleV1ById operation.
/// </summary>
public sealed record GetApiPeopleV1ByIdRequest
{
    /// <summary>
    /// The person's SaaS Manager ID (UUID) or an email address.
    /// </summary>
    public required string Id { get; init; }
}
