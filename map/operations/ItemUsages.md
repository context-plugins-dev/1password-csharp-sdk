<!-- Generated file — do not edit; regenerated with the SDK. -->

# ItemUsages — operations

Accessor: `client.ItemUsages` · Source: `src/Password1/Api/ItemUsages.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListItemUsagesV2

- **Server group**: `Default1PasswordEventsAuditEventsApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `ListItemUsagesV2(ListItemUsagesV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ItemUsageResponse`
- **Error**: `ApiException<ListItemUsagesV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordEventsAuditEventsApi([NotNullWhen(true)] out Error1PasswordEventsAuditEventsApi? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListItemUsagesV2Request` | `src/Password1/Requests/ItemUsages/ListItemUsagesV2Request.cs` |
| `EventRequest` | `src/Password1/Models/EventRequest.cs` |
| `ItemUsageResponse` | `src/Password1/Models/ItemUsageResponse.cs` |
| `ListItemUsagesV2Error` | `src/Password1/Errors/ListItemUsagesV2Error.cs` |
| `Error1PasswordEventsAuditEventsApi` | `src/Password1/Models/Error1PasswordEventsAuditEventsApi.cs` |

