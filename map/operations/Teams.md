<!-- Generated file — do not edit; regenerated with the SDK. -->

# Teams — operations

Accessor: `client.Teams` · Source: `src/Password1/Api/Teams.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteApiPeopleV1TeamsById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `People.Write`)
- **Signature**: `DeleteApiPeopleV1TeamsById(DeleteApiPeopleV1TeamsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApiPeopleV1TeamsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApiPeopleV1TeamsByIdRequest` | `src/Password1/Requests/Teams/DeleteApiPeopleV1TeamsByIdRequest.cs` |
| `DeleteApiPeopleV1TeamsByIdError` | `src/Password1/Errors/DeleteApiPeopleV1TeamsByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiPeopleV1TeamsById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `People.Read`)
- **Signature**: `GetApiPeopleV1TeamsById(GetApiPeopleV1TeamsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TeamListItem`
- **Error**: `ApiException<GetApiPeopleV1TeamsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiPeopleV1TeamsByIdRequest` | `src/Password1/Requests/Teams/GetApiPeopleV1TeamsByIdRequest.cs` |
| `TeamListItem` | `src/Password1/Models/TeamListItem.cs` |
| `GetApiPeopleV1TeamsByIdError` | `src/Password1/Errors/GetApiPeopleV1TeamsByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiPeopleV1TeamsList

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `People.Read`)
- **Signature**: `GetApiPeopleV1TeamsList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamListItem>`
- **Error**: `ApiException<GetApiPeopleV1TeamsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamListItem` | `src/Password1/Models/TeamListItem.cs` |
| `GetApiPeopleV1TeamsListError` | `src/Password1/Errors/GetApiPeopleV1TeamsListError.cs` |

### GetApiPeopleV1TeamsTree

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `People.Read`)
- **Signature**: `GetApiPeopleV1TeamsTree(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamTree>`
- **Error**: `ApiException<GetApiPeopleV1TeamsTreeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamTree` | `src/Password1/Models/TeamTree.cs` |
| `GetApiPeopleV1TeamsTreeError` | `src/Password1/Errors/GetApiPeopleV1TeamsTreeError.cs` |

### PutApiPeopleV1Teams

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `People.Write`)
- **Signature**: `PutApiPeopleV1Teams(PutApiPeopleV1TeamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TeamListItem`
- **Error**: `ApiException<PutApiPeopleV1TeamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApiPeopleV1TeamsRequest` | `src/Password1/Requests/Teams/PutApiPeopleV1TeamsRequest.cs` |
| `TeamListItem` | `src/Password1/Models/TeamListItem.cs` |
| `PutApiPeopleV1TeamsError` | `src/Password1/Errors/PutApiPeopleV1TeamsError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

