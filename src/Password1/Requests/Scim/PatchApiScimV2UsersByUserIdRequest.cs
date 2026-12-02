using System;
using Password1.Models;

namespace Password1.Requests.Scim;

/// <summary>
/// The inputs of the PatchApiScimV2UsersByUserId operation.
/// </summary>
public sealed record PatchApiScimV2UsersByUserIdRequest
{
    /// <summary>
    /// The user's SCIM resource ID.
    /// </summary>
    public required Guid UserId { get; init; }

    public required ScimPatch Body { get; init; }
}
