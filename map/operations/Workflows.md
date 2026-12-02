<!-- Generated file — do not edit; regenerated with the SDK. -->

# Workflows — operations

Accessor: `client.Workflows` · Source: `src/Password1/Api/Workflows.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApiWorkflowsV1

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Workflows.Read`)
- **Signature**: `GetApiWorkflowsV1(GetApiWorkflowsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`
- **Returns**: `WorkflowPage`
- **Error**: `ApiException<GetApiWorkflowsV1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiWorkflowsV1Request` | `src/Password1/Requests/Workflows/GetApiWorkflowsV1Request.cs` |
| `WorkflowPage` | `src/Password1/Models/WorkflowPage.cs` |
| `GetApiWorkflowsV1Error` | `src/Password1/Errors/GetApiWorkflowsV1Error.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiWorkflowsV1ByWorkflowId

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Workflows.Read`)
- **Signature**: `GetApiWorkflowsV1ByWorkflowId(GetApiWorkflowsV1ByWorkflowIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowId`
- **Returns**: `WorkflowPage`
- **Error**: `ApiException<GetApiWorkflowsV1ByWorkflowIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiWorkflowsV1ByWorkflowIdRequest` | `src/Password1/Requests/Workflows/GetApiWorkflowsV1ByWorkflowIdRequest.cs` |
| `WorkflowPage` | `src/Password1/Models/WorkflowPage.cs` |
| `GetApiWorkflowsV1ByWorkflowIdError` | `src/Password1/Errors/GetApiWorkflowsV1ByWorkflowIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiWorkflowsV1ByWorkflowIdRuns

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Workflows.Runs.Read`)
- **Signature**: `GetApiWorkflowsV1ByWorkflowIdRuns(GetApiWorkflowsV1ByWorkflowIdRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowId`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`, `variables` ← `Variables`
- **Returns**: `WorkflowRunPage`
- **Error**: `ApiException<GetApiWorkflowsV1ByWorkflowIdRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiWorkflowsV1ByWorkflowIdRunsRequest` | `src/Password1/Requests/Workflows/GetApiWorkflowsV1ByWorkflowIdRunsRequest.cs` |
| `WorkflowRunPage` | `src/Password1/Models/WorkflowRunPage.cs` |
| `GetApiWorkflowsV1ByWorkflowIdRunsError` | `src/Password1/Errors/GetApiWorkflowsV1ByWorkflowIdRunsError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiWorkflowsV1ByWorkflowIdRunsByRunId

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Workflows.Runs.Read`)
- **Signature**: `GetApiWorkflowsV1ByWorkflowIdRunsByRunId(GetApiWorkflowsV1ByWorkflowIdRunsByRunIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowId`, `RunId`
- **Query params (wire ← C#)**: `variables` ← `Variables`
- **Returns**: `WorkflowRunPage`
- **Error**: `ApiException<GetApiWorkflowsV1ByWorkflowIdRunsByRunIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiWorkflowsV1ByWorkflowIdRunsByRunIdRequest` | `src/Password1/Requests/Workflows/GetApiWorkflowsV1ByWorkflowIdRunsByRunIdRequest.cs` |
| `WorkflowRunPage` | `src/Password1/Models/WorkflowRunPage.cs` |
| `GetApiWorkflowsV1ByWorkflowIdRunsByRunIdError` | `src/Password1/Errors/GetApiWorkflowsV1ByWorkflowIdRunsByRunIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalName

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Workflows.Runs.Execute`)
- **Signature**: `PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalName(PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowId`, `RunId`, `ActivityId`, `SignalName`
- **Query params (wire ← C#)**: `iterationId` ← `IterationId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameRequest` | `src/Password1/Requests/Workflows/PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameRequest.cs` |
| `PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError` | `src/Password1/Errors/PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

