<!-- Generated file — do not edit; regenerated with the SDK. -->

# Devices — operations

Accessor: `client.Devices` · Source: `src/Password1/Api/Devices.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteApiAssetsV1ById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Assets.Write`)
- **Signature**: `DeleteApiAssetsV1ById(DeleteApiAssetsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApiAssetsV1ByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApiAssetsV1ByIdRequest` | `src/Password1/Requests/Devices/DeleteApiAssetsV1ByIdRequest.cs` |
| `DeleteApiAssetsV1ByIdError` | `src/Password1/Errors/DeleteApiAssetsV1ByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiAssetsV1

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Assets.Read`)
- **Signature**: `GetApiAssetsV1(GetApiAssetsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`
- **Returns**: `DevicePage`
- **Error**: `ApiException<GetApiAssetsV1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiAssetsV1Request` | `src/Password1/Requests/Devices/GetApiAssetsV1Request.cs` |
| `DevicePage` | `src/Password1/Models/DevicePage.cs` |
| `GetApiAssetsV1Error` | `src/Password1/Errors/GetApiAssetsV1Error.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiAssetsV1ById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Assets.Read`)
- **Signature**: `GetApiAssetsV1ById(GetApiAssetsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Device`
- **Error**: `ApiException<GetApiAssetsV1ByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiAssetsV1ByIdRequest` | `src/Password1/Requests/Devices/GetApiAssetsV1ByIdRequest.cs` |
| `Device` | `src/Password1/Models/Device.cs` |
| `GetApiAssetsV1ByIdError` | `src/Password1/Errors/GetApiAssetsV1ByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiAssetsV1Customfields

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Assets.Read`)
- **Signature**: `GetApiAssetsV1Customfields(GetApiAssetsV1CustomfieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`
- **Returns**: `DeviceCustomFieldPage`
- **Error**: `ApiException<GetApiAssetsV1CustomfieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiAssetsV1CustomfieldsRequest` | `src/Password1/Requests/Devices/GetApiAssetsV1CustomfieldsRequest.cs` |
| `DeviceCustomFieldPage` | `src/Password1/Models/DeviceCustomFieldPage.cs` |
| `GetApiAssetsV1CustomfieldsError` | `src/Password1/Errors/GetApiAssetsV1CustomfieldsError.cs` |

### PatchApiAssetsV1ById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Assets.Write`)
- **Signature**: `PatchApiAssetsV1ById(PatchApiAssetsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Device`
- **Error**: `ApiException<PatchApiAssetsV1ByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchApiAssetsV1ByIdRequest` | `src/Password1/Requests/Devices/PatchApiAssetsV1ByIdRequest.cs` |
| `DevicePatch` | `src/Password1/Models/DevicePatch.cs` |
| `Device` | `src/Password1/Models/Device.cs` |
| `PatchApiAssetsV1ByIdError` | `src/Password1/Errors/PatchApiAssetsV1ByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### PutApiAssetsV1ById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Assets.Write`)
- **Signature**: `PutApiAssetsV1ById(PutApiAssetsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Device`
- **Error**: `ApiException<PutApiAssetsV1ByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApiAssetsV1ByIdRequest` | `src/Password1/Requests/Devices/PutApiAssetsV1ByIdRequest.cs` |
| `Device` | `src/Password1/Models/Device.cs` |
| `PutApiAssetsV1ByIdError` | `src/Password1/Errors/PutApiAssetsV1ByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

