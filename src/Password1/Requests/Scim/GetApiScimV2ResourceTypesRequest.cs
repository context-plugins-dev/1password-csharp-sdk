namespace Password1.Requests.Scim;

/// <summary>
/// The inputs of the GetApiScimV2ResourceTypes operation.
/// </summary>
public sealed record GetApiScimV2ResourceTypesRequest
{
    public string? Filter { get; init; }
}
