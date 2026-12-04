<!-- Generated file — do not edit; regenerated with the SDK. -->

# AuthenticationApi — operations

Accessor: `client.AuthenticationApi` · Source: `src/Password1/Api/AuthenticationApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetConnectAuthorize

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Signature**: `GetConnectAuthorize(GetConnectAuthorizeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResponseType`, `ClientId`, `RedirectUri`, `Scope`
- **Query params (wire ← C#)**: `response_type` ← `ResponseType`, `client_id` ← `ClientId`, `redirect_uri` ← `RedirectUri`, `scope` ← `Scope`, `state` ← `State`, `prompt` ← `Prompt`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetConnectAuthorizeRequest` | `src/Password1/Requests/AuthenticationApi/GetConnectAuthorizeRequest.cs` |

### PostConnectToken

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.ClientBasicAuth`
- **Signature**: `PostConnectToken(PostConnectTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GrantType`
- **Returns**: `TokenResponse`
- **Error**: `ApiException<PostConnectTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectToken400ErrorPostConnectToken([NotNullWhen(true)] out ConnectToken400ErrorPostConnectToken? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostConnectTokenRequest` | `src/Password1/Requests/AuthenticationApi/PostConnectTokenRequest.cs` |
| `GrantType` | `src/Password1/Models/Enums/GrantType.cs` |
| `TokenResponse` | `src/Password1/Models/TokenResponse.cs` |
| `PostConnectTokenError` | `src/Password1/Errors/PostConnectTokenError.cs` |
| `ConnectToken400ErrorPostConnectToken` | `src/Password1/Models/ConnectToken400ErrorPostConnectToken.cs` |

