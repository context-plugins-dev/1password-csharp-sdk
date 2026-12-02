namespace Password1.Requests.Teams;

/// <summary>
/// The inputs of the DeleteApiPeopleV1TeamsById operation.
/// </summary>
public sealed record DeleteApiPeopleV1TeamsByIdRequest
{
    /// <summary>
    /// The team's ID.
    /// </summary>
    public required string Id { get; init; }
}
