namespace Password1.Requests.Activity;

/// <summary>
/// The inputs of the ListActivity operation.
/// </summary>
public sealed record ListActivityRequest
{
    /// <summary>
    /// Maximum number of activity records to return.
    /// </summary>
    public int Limit { get; init; } = 50;

    /// <summary>
    /// Number of activity records to skip before returning results.
    /// </summary>
    public int Offset { get; init; } = 0;
}
