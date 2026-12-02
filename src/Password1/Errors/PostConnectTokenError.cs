using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Password1.Core.ErrorResponse;
using Password1.Core.Models;
using Password1.Models;

namespace Password1.Errors;

public sealed class PostConnectTokenError : ApiError
{
    private readonly Optional<ConnectToken400Error1> _connectToken400Error1Value;

    private PostConnectTokenError(Optional<ConnectToken400Error1> connectToken400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _connectToken400Error1Value = connectToken400Error1Value;
    }

    private static PostConnectTokenError AsConnectToken400Error1(ConnectToken400Error1 value) =>
        new(Optional<ConnectToken400Error1>.Some(value), default);

    private static PostConnectTokenError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetConnectToken400Error1([NotNullWhen(true)] out ConnectToken400Error1? value) =>
        _connectToken400Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConnectToken400Error1, TResult> onConnectToken400Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConnectToken400Error1(out var connectToken400Error1Value) => onConnectToken400Error1(
                connectToken400Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PostConnectTokenError)} holds no value.")
        };

    public void Match(Action<ConnectToken400Error1> onConnectToken400Error1, Action<RawError> otherwise)
    {
        if (TryGetConnectToken400Error1(out var connectToken400Error1Value)) onConnectToken400Error1(
            connectToken400Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PostConnectTokenError)} holds no value.");
    }

    private static Task<PostConnectTokenError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConnectToken400Error1>().As(AsConnectToken400Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostConnectTokenError> Response { get; } = new(Create);
}
