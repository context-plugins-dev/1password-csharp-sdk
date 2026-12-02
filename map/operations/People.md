<!-- Generated file — do not edit; regenerated with the SDK. -->

# People — operations

Accessor: `client.People` · Source: `src/Password1/Api/People.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApiPeopleV1

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `People.Read`)
- **Signature**: `GetApiPeopleV1(GetApiPeopleV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`
- **Returns**: `PersonPage`
- **Error**: `ApiException<GetApiPeopleV1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiPeopleV1Request` | `src/Password1/Requests/People/GetApiPeopleV1Request.cs` |
| `PersonPage` | `src/Password1/Models/PersonPage.cs` |
| `GetApiPeopleV1Error` | `src/Password1/Errors/GetApiPeopleV1Error.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiPeopleV1ById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `People.Read`)
- **Signature**: `GetApiPeopleV1ById(GetApiPeopleV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Person`
- **Error**: `ApiException<GetApiPeopleV1ByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiPeopleV1ByIdRequest` | `src/Password1/Requests/People/GetApiPeopleV1ByIdRequest.cs` |
| `Person` | `src/Password1/Models/Person.cs` |
| `GetApiPeopleV1ByIdError` | `src/Password1/Errors/GetApiPeopleV1ByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiPeopleV1ByIdApps

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `People.Read`)
- **Signature**: `GetApiPeopleV1ByIdApps(GetApiPeopleV1ByIdAppsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`
- **Returns**: `PersonAppPage`
- **Error**: `ApiException<GetApiPeopleV1ByIdAppsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiPeopleV1ByIdAppsRequest` | `src/Password1/Requests/People/GetApiPeopleV1ByIdAppsRequest.cs` |
| `PersonAppPage` | `src/Password1/Models/PersonAppPage.cs` |
| `GetApiPeopleV1ByIdAppsError` | `src/Password1/Errors/GetApiPeopleV1ByIdAppsError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### PatchApiPeopleV1ById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `People.Write`)
- **Signature**: `PatchApiPeopleV1ById(PatchApiPeopleV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Person`
- **Error**: `ApiException<PatchApiPeopleV1ByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchApiPeopleV1ByIdRequest` | `src/Password1/Requests/People/PatchApiPeopleV1ByIdRequest.cs` |
| `PersonPatch` | `src/Password1/Models/PersonPatch.cs` |
| `Person` | `src/Password1/Models/Person.cs` |
| `PatchApiPeopleV1ByIdError` | `src/Password1/Errors/PatchApiPeopleV1ByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### PutApiPeopleV1ById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `People.Write`)
- **Signature**: `PutApiPeopleV1ById(PutApiPeopleV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Person`
- **Error**: `ApiException<PutApiPeopleV1ByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApiPeopleV1ByIdRequest` | `src/Password1/Requests/People/PutApiPeopleV1ByIdRequest.cs` |
| `PersonPut` | `src/Password1/Models/PersonPut.cs` |
| `Person` | `src/Password1/Models/Person.cs` |
| `PutApiPeopleV1ByIdError` | `src/Password1/Errors/PutApiPeopleV1ByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

