using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Password1.Core.ErrorResponse;
using Password1.Core.Models;

namespace Password1.Errors;

public sealed class GetApiAssetsV1CustomfieldsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetApiAssetsV1CustomfieldsError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetApiAssetsV1CustomfieldsError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetApiAssetsV1CustomfieldsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetApiAssetsV1CustomfieldsError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetApiAssetsV1CustomfieldsError)} holds no value.");
    }

    private static Task<GetApiAssetsV1CustomfieldsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 403 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetApiAssetsV1CustomfieldsError> Response { get; } = new(Create);
}
