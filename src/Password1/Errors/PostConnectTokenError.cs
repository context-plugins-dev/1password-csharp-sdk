using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Password1.Core.ErrorResponse;
using Password1.Core.Models;
using Password1.Models;

namespace Password1.Errors;

public sealed class PostConnectTokenError : ApiError
{
    private readonly Optional<ConnectToken400ErrorPostConnectToken> _connectToken400ErrorPostConnectTokenValue;

    private PostConnectTokenError(Optional<ConnectToken400ErrorPostConnectToken> connectToken400ErrorPostConnectTokenValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _connectToken400ErrorPostConnectTokenValue = connectToken400ErrorPostConnectTokenValue;
    }

    private static PostConnectTokenError AsConnectToken400ErrorPostConnectToken(ConnectToken400ErrorPostConnectToken value) =>
        new(Optional<ConnectToken400ErrorPostConnectToken>.Some(value), default);

    private static PostConnectTokenError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetConnectToken400ErrorPostConnectToken([NotNullWhen(true)] out ConnectToken400ErrorPostConnectToken? value) =>
        _connectToken400ErrorPostConnectTokenValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConnectToken400ErrorPostConnectToken, TResult> onConnectToken400ErrorPostConnectToken,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConnectToken400ErrorPostConnectToken(
                out var connectToken400ErrorPostConnectTokenValue) => onConnectToken400ErrorPostConnectToken(
                connectToken400ErrorPostConnectTokenValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PostConnectTokenError)} holds no value.")
        };

    public void Match(Action<ConnectToken400ErrorPostConnectToken> onConnectToken400ErrorPostConnectToken,
        Action<RawError> otherwise)
    {
        if (TryGetConnectToken400ErrorPostConnectToken(
            out var connectToken400ErrorPostConnectTokenValue)) onConnectToken400ErrorPostConnectToken(
            connectToken400ErrorPostConnectTokenValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PostConnectTokenError)} holds no value.");
    }

    private static Task<PostConnectTokenError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConnectToken400ErrorPostConnectToken>().As(AsConnectToken400ErrorPostConnectToken),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostConnectTokenError> Response { get; } = new(Create);
}
