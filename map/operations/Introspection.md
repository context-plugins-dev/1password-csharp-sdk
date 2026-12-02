<!-- Generated file — do not edit; regenerated with the SDK. -->

# Introspection — operations

Accessor: `client.Introspection` · Source: `src/Password1/Api/Introspection.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### IntrospectToken

- **Server group**: `Default1PasswordEventsAuditEventsApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `IntrospectToken(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TokenIntrospection`
- **Error**: `ApiException<IntrospectTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordEventsAuditEventsApi([NotNullWhen(true)] out Error1PasswordEventsAuditEventsApi? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TokenIntrospection` | `src/Password1/Models/TokenIntrospection.cs` |
| `IntrospectTokenError` | `src/Password1/Errors/IntrospectTokenError.cs` |
| `Error1PasswordEventsAuditEventsApi` | `src/Password1/Models/Error1PasswordEventsAuditEventsApi.cs` |

