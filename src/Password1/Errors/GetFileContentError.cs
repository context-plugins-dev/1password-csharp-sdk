using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Password1.Core.ErrorResponse;
using Password1.Core.Models;
using Password1.Models;

namespace Password1.Errors;

public sealed class GetFileContentError : ApiError
{
    private readonly Optional<Error1PasswordConnectServerActivityApi> _error1PasswordConnectServerActivityApiValue;

    private GetFileContentError(Optional<Error1PasswordConnectServerActivityApi> error1PasswordConnectServerActivityApiValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _error1PasswordConnectServerActivityApiValue = error1PasswordConnectServerActivityApiValue;
    }

    private static GetFileContentError AsError1PasswordConnectServerActivityApi(Error1PasswordConnectServerActivityApi value) =>
        new(Optional<Error1PasswordConnectServerActivityApi>.Some(value), default);

    private static GetFileContentError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value) =>
        _error1PasswordConnectServerActivityApiValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error1PasswordConnectServerActivityApi, TResult> onError1PasswordConnectServerActivityApi,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError1PasswordConnectServerActivityApi(
                out var error1PasswordConnectServerActivityApiValue) => onError1PasswordConnectServerActivityApi(
                error1PasswordConnectServerActivityApiValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetFileContentError)} holds no value.")
        };

    public void Match(Action<Error1PasswordConnectServerActivityApi> onError1PasswordConnectServerActivityApi,
        Action<RawError> otherwise)
    {
        if (TryGetError1PasswordConnectServerActivityApi(
            out var error1PasswordConnectServerActivityApiValue)) onError1PasswordConnectServerActivityApi(
            error1PasswordConnectServerActivityApiValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetFileContentError)} holds no value.");
    }

    private static Task<GetFileContentError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 404 => response.Json<Error1PasswordConnectServerActivityApi>().As(
                AsError1PasswordConnectServerActivityApi),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetFileContentError> Response { get; } = new(Create);
}
