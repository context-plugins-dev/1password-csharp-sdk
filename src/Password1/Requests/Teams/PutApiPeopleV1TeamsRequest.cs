using Password1.Models;

namespace Password1.Requests.Teams;

/// <summary>
/// The inputs of the PutApiPeopleV1Teams operation.
/// </summary>
public sealed record PutApiPeopleV1TeamsRequest
{
    public TeamListItem? Body { get; init; }
}
