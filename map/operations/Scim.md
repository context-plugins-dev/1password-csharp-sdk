<!-- Generated file — do not edit; regenerated with the SDK. -->

# Scim — operations

Accessor: `client.Scim` · Source: `src/Password1/Api/Scim.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteApiScimV2UsersByUserId

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Users.Write`)
- **Signature**: `DeleteApiScimV2UsersByUserId(DeleteApiScimV2UsersByUserIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApiScimV2UsersByUserIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApiScimV2UsersByUserIdRequest` | `src/Password1/Requests/Scim/DeleteApiScimV2UsersByUserIdRequest.cs` |
| `DeleteApiScimV2UsersByUserIdError` | `src/Password1/Errors/DeleteApiScimV2UsersByUserIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiScimV2ResourceTypes

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Signature**: `GetApiScimV2ResourceTypes(GetApiScimV2ResourceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`
- **Returns**: `ScimResourceTypeScimListResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetApiScimV2ResourceTypesRequest` | `src/Password1/Requests/Scim/GetApiScimV2ResourceTypesRequest.cs` |
| `ScimResourceTypeScimListResponse` | `src/Password1/Models/ScimResourceTypeScimListResponse.cs` |

### GetApiScimV2ResourceTypesUser

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Signature**: `GetApiScimV2ResourceTypesUser(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ScimResourceType`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ScimResourceType` | `src/Password1/Models/ScimResourceType.cs` |

### GetApiScimV2Users

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Signature**: `GetApiScimV2Users(GetApiScimV2UsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `startIndex` ← `StartIndex`, `count` ← `Count`, `filter` ← `Filter`
- **Returns**: `ScimUserScimListResponse`
- **Error**: `ApiException<GetApiScimV2UsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiScimV2UsersRequest` | `src/Password1/Requests/Scim/GetApiScimV2UsersRequest.cs` |
| `ScimUserScimListResponse` | `src/Password1/Models/ScimUserScimListResponse.cs` |
| `GetApiScimV2UsersError` | `src/Password1/Errors/GetApiScimV2UsersError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiScimV2UsersByUserId

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Signature**: `GetApiScimV2UsersByUserId(GetApiScimV2UsersByUserIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`
- **Returns**: `ScimUser`
- **Error**: `ApiException<GetApiScimV2UsersByUserIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiScimV2UsersByUserIdRequest` | `src/Password1/Requests/Scim/GetApiScimV2UsersByUserIdRequest.cs` |
| `ScimUser` | `src/Password1/Models/ScimUser.cs` |
| `GetApiScimV2UsersByUserIdError` | `src/Password1/Errors/GetApiScimV2UsersByUserIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### PatchApiScimV2UsersByUserId

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Users.Write`)
- **Signature**: `PatchApiScimV2UsersByUserId(PatchApiScimV2UsersByUserIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `Body`
- **Returns**: `ScimUser`
- **Error**: `ApiException<PatchApiScimV2UsersByUserIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchApiScimV2UsersByUserIdRequest` | `src/Password1/Requests/Scim/PatchApiScimV2UsersByUserIdRequest.cs` |
| `ScimPatch` | `src/Password1/Models/ScimPatch.cs` |
| `ScimUser` | `src/Password1/Models/ScimUser.cs` |
| `PatchApiScimV2UsersByUserIdError` | `src/Password1/Errors/PatchApiScimV2UsersByUserIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### PostApiScimV2Users

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Users.Write`)
- **Signature**: `PostApiScimV2Users(PostApiScimV2UsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ScimUser`
- **Error**: `ApiException<PostApiScimV2UsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostApiScimV2UsersRequest` | `src/Password1/Requests/Scim/PostApiScimV2UsersRequest.cs` |
| `ScimUser` | `src/Password1/Models/ScimUser.cs` |
| `PostApiScimV2UsersError` | `src/Password1/Errors/PostApiScimV2UsersError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### PutApiScimV2UsersByUserId

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Users.Write`)
- **Signature**: `PutApiScimV2UsersByUserId(PutApiScimV2UsersByUserIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `Body`
- **Returns**: `ScimUser`
- **Error**: `ApiException<PutApiScimV2UsersByUserIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApiScimV2UsersByUserIdRequest` | `src/Password1/Requests/Scim/PutApiScimV2UsersByUserIdRequest.cs` |
| `ScimUser` | `src/Password1/Models/ScimUser.cs` |
| `PutApiScimV2UsersByUserIdError` | `src/Password1/Errors/PutApiScimV2UsersByUserIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

