using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Password1.Core.ErrorResponse;
using Password1.Core.Models;
using Password1.Models;

namespace Password1.Errors;

public sealed class GetApiScimV2UsersByUserIdError : ApiError
{
    private readonly Optional<ErrorSaaSManagerApplicationsApi> _errorSaaSManagerApplicationsApiValue;

    private GetApiScimV2UsersByUserIdError(Optional<ErrorSaaSManagerApplicationsApi> errorSaaSManagerApplicationsApiValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorSaaSManagerApplicationsApiValue = errorSaaSManagerApplicationsApiValue;
    }

    private static GetApiScimV2UsersByUserIdError AsErrorSaaSManagerApplicationsApi(ErrorSaaSManagerApplicationsApi value) =>
        new(Optional<ErrorSaaSManagerApplicationsApi>.Some(value), default);

    private static GetApiScimV2UsersByUserIdError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value) =>
        _errorSaaSManagerApplicationsApiValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorSaaSManagerApplicationsApi, TResult> onErrorSaaSManagerApplicationsApi,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorSaaSManagerApplicationsApi(
                out var errorSaaSManagerApplicationsApiValue) => onErrorSaaSManagerApplicationsApi(
                errorSaaSManagerApplicationsApiValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetApiScimV2UsersByUserIdError)} holds no value.")
        };

    public void Match(Action<ErrorSaaSManagerApplicationsApi> onErrorSaaSManagerApplicationsApi,
        Action<RawError> otherwise)
    {
        if (TryGetErrorSaaSManagerApplicationsApi(
            out var errorSaaSManagerApplicationsApiValue)) onErrorSaaSManagerApplicationsApi(
            errorSaaSManagerApplicationsApiValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetApiScimV2UsersByUserIdError)} holds no value.");
    }

    private static Task<GetApiScimV2UsersByUserIdError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ErrorSaaSManagerApplicationsApi>().As(AsErrorSaaSManagerApplicationsApi),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetApiScimV2UsersByUserIdError> Response { get; } = new(Create);
}
