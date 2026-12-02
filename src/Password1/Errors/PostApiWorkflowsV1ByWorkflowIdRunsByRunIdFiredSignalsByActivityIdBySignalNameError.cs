using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Password1.Core.ErrorResponse;
using Password1.Core.Models;
using Password1.Models;

namespace Password1.Errors;

public sealed class PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError : ApiError
{
    private readonly Optional<ErrorSaaSManagerApplicationsApi> _errorSaaSManagerApplicationsApiValue;

    private readonly Optional<RawError> _noContentValue;

    private PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError(Optional<ErrorSaaSManagerApplicationsApi> errorSaaSManagerApplicationsApiValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorSaaSManagerApplicationsApiValue = errorSaaSManagerApplicationsApiValue;
        _noContentValue = noContentValue;
    }

    private static PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError AsErrorSaaSManagerApplicationsApi(ErrorSaaSManagerApplicationsApi value) =>
        new(Optional<ErrorSaaSManagerApplicationsApi>.Some(value), default, default);

    private static PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value) =>
        _errorSaaSManagerApplicationsApiValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorSaaSManagerApplicationsApi, TResult> onErrorSaaSManagerApplicationsApi,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorSaaSManagerApplicationsApi(
                out var errorSaaSManagerApplicationsApiValue) => onErrorSaaSManagerApplicationsApi(
                errorSaaSManagerApplicationsApiValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError)} holds no value.")
        };

    public void Match(Action<ErrorSaaSManagerApplicationsApi> onErrorSaaSManagerApplicationsApi,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetErrorSaaSManagerApplicationsApi(
            out var errorSaaSManagerApplicationsApiValue)) onErrorSaaSManagerApplicationsApi(
            errorSaaSManagerApplicationsApiValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError)} holds no value.");
    }

    private static Task<PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 404 or 409 => response.Json<ErrorSaaSManagerApplicationsApi>().As(AsErrorSaaSManagerApplicationsApi),
            401 or 403 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError> Response { get; } = new(
        Create);
}
