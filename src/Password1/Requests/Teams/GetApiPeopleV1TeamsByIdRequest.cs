namespace Password1.Requests.Teams;

/// <summary>
/// The inputs of the GetApiPeopleV1TeamsById operation.
/// </summary>
public sealed record GetApiPeopleV1TeamsByIdRequest
{
    /// <summary>
    /// The team's ID.
    /// </summary>
    public required string Id { get; init; }
}
