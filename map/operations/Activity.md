<!-- Generated file — do not edit; regenerated with the SDK. -->

# Activity — operations

Accessor: `client.Activity` · Source: `src/Password1/Api/Activity.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApiActivity

- **Server group**: `Default1PasswordConnectActivityApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `GetApiActivity(GetApiActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<ApiRequestModel>`
- **Error**: `ApiException<GetApiActivityError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiActivityRequest` | `src/Password1/Requests/Activity/GetApiActivityRequest.cs` |
| `ApiRequestModel` | `src/Password1/Models/ApiRequestModel.cs` |
| `GetApiActivityError` | `src/Password1/Errors/GetApiActivityError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### ListActivity

- **Server group**: `Default1PasswordConnectActivityApi`
- **Signature**: `ListActivity(ListActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<ApiRequestModel>`
- **Error**: `ApiException<ListActivityError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListActivityRequest` | `src/Password1/Requests/Activity/ListActivityRequest.cs` |
| `ApiRequestModel` | `src/Password1/Models/ApiRequestModel.cs` |
| `ListActivityError` | `src/Password1/Errors/ListActivityError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

