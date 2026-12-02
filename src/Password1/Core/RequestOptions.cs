using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Password1.Core.Hooks;
using Password1.Core.Models;

namespace Password1.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<HeaderParam>? Headers { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }
}
