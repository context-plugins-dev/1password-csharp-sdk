<!-- Generated file — do not edit; regenerated with the SDK. -->

# Activity — operations

Accessor: `client.Activity` · Source: `src/Password1/Api/Activity.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListActivity

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `ListActivity(ListActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<ApiRequestModel>`
- **Error**: `ApiException<ListActivityError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListActivityRequest` | `src/Password1/Requests/Activity/ListActivityRequest.cs` |
| `ApiRequestModel` | `src/Password1/Models/ApiRequestModel.cs` |
| `ListActivityError` | `src/Password1/Errors/ListActivityError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

