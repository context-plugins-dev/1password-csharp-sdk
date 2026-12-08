namespace Password1.Requests.Activity;

/// <summary>
/// The inputs of the GetApiActivity operation.
/// </summary>
public sealed record GetApiActivityRequest
{
    /// <summary>
    /// How many API Events should be retrieved in a single request.
    /// </summary>
    public int Limit { get; init; } = 50;

    /// <summary>
    /// How far into the collection of API Events should the response start
    /// </summary>
    public int Offset { get; init; } = 0;
}
