using Password1.Models;

namespace Password1.Requests.ItemUsages;

/// <summary>
/// The inputs of the ListItemUsagesV2 operation.
/// </summary>
public sealed record ListItemUsagesV2Request
{
    public required EventRequest Body { get; init; }
}
