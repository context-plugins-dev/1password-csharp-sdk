using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Password1.Core.ErrorResponse;
using Password1.Core.Models;
using Password1.Models;

namespace Password1.Errors;

public sealed class GetFileByIdError : ApiError
{
    private readonly Optional<Error1PasswordConnectActivityApi> _error1PasswordConnectActivityApiValue;

    private GetFileByIdError(Optional<Error1PasswordConnectActivityApi> error1PasswordConnectActivityApiValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _error1PasswordConnectActivityApiValue = error1PasswordConnectActivityApiValue;
    }

    private static GetFileByIdError AsError1PasswordConnectActivityApi(Error1PasswordConnectActivityApi value) =>
        new(Optional<Error1PasswordConnectActivityApi>.Some(value), default);

    private static GetFileByIdError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value) =>
        _error1PasswordConnectActivityApiValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error1PasswordConnectActivityApi, TResult> onError1PasswordConnectActivityApi,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError1PasswordConnectActivityApi(
                out var error1PasswordConnectActivityApiValue) => onError1PasswordConnectActivityApi(
                error1PasswordConnectActivityApiValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetFileByIdError)} holds no value.")
        };

    public void Match(Action<Error1PasswordConnectActivityApi> onError1PasswordConnectActivityApi,
        Action<RawError> otherwise)
    {
        if (TryGetError1PasswordConnectActivityApi(
            out var error1PasswordConnectActivityApiValue)) onError1PasswordConnectActivityApi(
            error1PasswordConnectActivityApiValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetFileByIdError)} holds no value.");
    }

    private static Task<GetFileByIdError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 404 => response.Json<Error1PasswordConnectActivityApi>().As(AsError1PasswordConnectActivityApi),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetFileByIdError> Response { get; } = new(Create);
}
