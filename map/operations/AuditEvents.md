<!-- Generated file — do not edit; regenerated with the SDK. -->

# AuditEvents — operations

Accessor: `client.AuditEvents` · Source: `src/Password1/Api/AuditEvents.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAuditEventsV2

- **Server group**: `Default1PasswordEventsAuditEventsApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `ListAuditEventsV2(ListAuditEventsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AuditEventResponse`
- **Error**: `ApiException<ListAuditEventsV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordEventsAuditEventsApi([NotNullWhen(true)] out Error1PasswordEventsAuditEventsApi? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditEventsV2Request` | `src/Password1/Requests/AuditEvents/ListAuditEventsV2Request.cs` |
| `EventRequest` | `src/Password1/Models/EventRequest.cs` |
| `AuditEventResponse` | `src/Password1/Models/AuditEventResponse.cs` |
| `ListAuditEventsV2Error` | `src/Password1/Errors/ListAuditEventsV2Error.cs` |
| `Error1PasswordEventsAuditEventsApi` | `src/Password1/Models/Error1PasswordEventsAuditEventsApi.cs` |

