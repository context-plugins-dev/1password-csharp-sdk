<!-- Generated file — do not edit; regenerated with the SDK. -->

# Applications — operations

Accessor: `client.Applications` · Source: `src/Password1/Api/Applications.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApiAppsV1

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Apps.Read`)
- **Signature**: `GetApiAppsV1(GetApiAppsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`
- **Returns**: `CustomerAppPage`
- **Error**: `ApiException<GetApiAppsV1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiAppsV1Request` | `src/Password1/Requests/Applications/GetApiAppsV1Request.cs` |
| `CustomerAppPage` | `src/Password1/Models/CustomerAppPage.cs` |
| `GetApiAppsV1Error` | `src/Password1/Errors/GetApiAppsV1Error.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiAppsV1ByAppId

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Apps.Read`)
- **Signature**: `GetApiAppsV1ByAppId(GetApiAppsV1ByAppIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Returns**: `App`
- **Error**: `ApiException<GetApiAppsV1ByAppIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiAppsV1ByAppIdRequest` | `src/Password1/Requests/Applications/GetApiAppsV1ByAppIdRequest.cs` |
| `App` | `src/Password1/Models/App.cs` |
| `GetApiAppsV1ByAppIdError` | `src/Password1/Errors/GetApiAppsV1ByAppIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiAppsV1ByAppIdUsers

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Apps.Users.Read`)
- **Signature**: `GetApiAppsV1ByAppIdUsers(GetApiAppsV1ByAppIdUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppId`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`
- **Returns**: `CustomerAppUserPage`
- **Error**: `ApiException<GetApiAppsV1ByAppIdUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiAppsV1ByAppIdUsersRequest` | `src/Password1/Requests/Applications/GetApiAppsV1ByAppIdUsersRequest.cs` |
| `CustomerAppUserPage` | `src/Password1/Models/CustomerAppUserPage.cs` |
| `GetApiAppsV1ByAppIdUsersError` | `src/Password1/Errors/GetApiAppsV1ByAppIdUsersError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiAppsV1Categories

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Apps.Read`)
- **Signature**: `GetApiAppsV1Categories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `HierarchicalTag`
- **Error**: `ApiException<GetApiAppsV1CategoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HierarchicalTag` | `src/Password1/Models/HierarchicalTag.cs` |
| `GetApiAppsV1CategoriesError` | `src/Password1/Errors/GetApiAppsV1CategoriesError.cs` |

### GetApiAppsV1Customfields

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Apps.Read`)
- **Signature**: `GetApiAppsV1Customfields(GetApiAppsV1CustomfieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`
- **Returns**: `CustomerAppFieldPage`
- **Error**: `ApiException<GetApiAppsV1CustomfieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiAppsV1CustomfieldsRequest` | `src/Password1/Requests/Applications/GetApiAppsV1CustomfieldsRequest.cs` |
| `CustomerAppFieldPage` | `src/Password1/Models/CustomerAppFieldPage.cs` |
| `GetApiAppsV1CustomfieldsError` | `src/Password1/Errors/GetApiAppsV1CustomfieldsError.cs` |

### PatchApiAppsV1ById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Apps.Write`)
- **Signature**: `PatchApiAppsV1ById(PatchApiAppsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `App`
- **Error**: `ApiException<PatchApiAppsV1ByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchApiAppsV1ByIdRequest` | `src/Password1/Requests/Applications/PatchApiAppsV1ByIdRequest.cs` |
| `AppPatch` | `src/Password1/Models/AppPatch.cs` |
| `App` | `src/Password1/Models/App.cs` |
| `PatchApiAppsV1ByIdError` | `src/Password1/Errors/PatchApiAppsV1ByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### PostApiAppsV1

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Apps.Write`)
- **Signature**: `PostApiAppsV1(PostApiAppsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `App`
- **Error**: `ApiException<PostApiAppsV1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostApiAppsV1Request` | `src/Password1/Requests/Applications/PostApiAppsV1Request.cs` |
| `AppPost` | `src/Password1/Models/AppPost.cs` |
| `App` | `src/Password1/Models/App.cs` |
| `PostApiAppsV1Error` | `src/Password1/Errors/PostApiAppsV1Error.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

