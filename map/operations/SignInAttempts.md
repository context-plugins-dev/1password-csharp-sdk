<!-- Generated file — do not edit; regenerated with the SDK. -->

# SignInAttempts — operations

Accessor: `client.SignInAttempts` · Source: `src/Password1/Api/SignInAttempts.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListSignInAttemptsV2

- **Server group**: `Default1PasswordEventsAuditEventsApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `ListSignInAttemptsV2(ListSignInAttemptsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SignInAttemptResponse`
- **Error**: `ApiException<ListSignInAttemptsV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordEventsAuditEventsApi([NotNullWhen(true)] out Error1PasswordEventsAuditEventsApi? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSignInAttemptsV2Request` | `src/Password1/Requests/SignInAttempts/ListSignInAttemptsV2Request.cs` |
| `EventRequest` | `src/Password1/Models/EventRequest.cs` |
| `SignInAttemptResponse` | `src/Password1/Models/SignInAttemptResponse.cs` |
| `ListSignInAttemptsV2Error` | `src/Password1/Errors/ListSignInAttemptsV2Error.cs` |
| `Error1PasswordEventsAuditEventsApi` | `src/Password1/Models/Error1PasswordEventsAuditEventsApi.cs` |

