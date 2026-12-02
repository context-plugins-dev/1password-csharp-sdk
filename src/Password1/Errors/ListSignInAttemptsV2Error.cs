using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Password1.Core.ErrorResponse;
using Password1.Core.Models;
using Password1.Models;

namespace Password1.Errors;

public sealed class ListSignInAttemptsV2Error : ApiError
{
    private readonly Optional<Error1PasswordEventsAuditEventsApi> _error1PasswordEventsAuditEventsApiValue;

    private ListSignInAttemptsV2Error(Optional<Error1PasswordEventsAuditEventsApi> error1PasswordEventsAuditEventsApiValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _error1PasswordEventsAuditEventsApiValue = error1PasswordEventsAuditEventsApiValue;
    }

    private static ListSignInAttemptsV2Error AsError1PasswordEventsAuditEventsApi(Error1PasswordEventsAuditEventsApi value) =>
        new(Optional<Error1PasswordEventsAuditEventsApi>.Some(value), default);

    private static ListSignInAttemptsV2Error AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetError1PasswordEventsAuditEventsApi([NotNullWhen(true)] out Error1PasswordEventsAuditEventsApi? value) =>
        _error1PasswordEventsAuditEventsApiValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error1PasswordEventsAuditEventsApi, TResult> onError1PasswordEventsAuditEventsApi,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError1PasswordEventsAuditEventsApi(
                out var error1PasswordEventsAuditEventsApiValue) => onError1PasswordEventsAuditEventsApi(
                error1PasswordEventsAuditEventsApiValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListSignInAttemptsV2Error)} holds no value.")
        };

    public void Match(Action<Error1PasswordEventsAuditEventsApi> onError1PasswordEventsAuditEventsApi,
        Action<RawError> otherwise)
    {
        if (TryGetError1PasswordEventsAuditEventsApi(
            out var error1PasswordEventsAuditEventsApiValue)) onError1PasswordEventsAuditEventsApi(
            error1PasswordEventsAuditEventsApiValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListSignInAttemptsV2Error)} holds no value.");
    }

    private static Task<ListSignInAttemptsV2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 429 => response.Json<Error1PasswordEventsAuditEventsApi>().As(AsError1PasswordEventsAuditEventsApi),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListSignInAttemptsV2Error> Response { get; } = new(Create);
}
