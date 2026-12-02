<!-- Generated file — do not edit; regenerated with the SDK. -->

# AuditLog — operations

Accessor: `client.AuditLog` · Source: `src/Password1/Api/AuditLog.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApiAuditV1Logs

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Signature**: `GetApiAuditV1Logs(GetApiAuditV1LogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`
- **Returns**: `LogEvents`
- **Error**: `ApiException<GetApiAuditV1LogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiAuditV1LogsRequest` | `src/Password1/Requests/AuditLog/GetApiAuditV1LogsRequest.cs` |
| `LogEvents` | `src/Password1/Models/LogEvents.cs` |
| `GetApiAuditV1LogsError` | `src/Password1/Errors/GetApiAuditV1LogsError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

