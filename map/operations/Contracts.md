<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contracts — operations

Accessor: `client.Contracts` · Source: `src/Password1/Api/Contracts.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteApiContractsV1ById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Contracts.Write`)
- **Signature**: `DeleteApiContractsV1ById(DeleteApiContractsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApiContractsV1ByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApiContractsV1ByIdRequest` | `src/Password1/Requests/Contracts/DeleteApiContractsV1ByIdRequest.cs` |
| `DeleteApiContractsV1ByIdError` | `src/Password1/Errors/DeleteApiContractsV1ByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiContractsV1

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Contracts.Read`)
- **Signature**: `GetApiContractsV1(GetApiContractsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `q` ← `Q`, `since` ← `Since`, `until` ← `Until`, `after` ← `After`, `limit` ← `Limit`
- **Returns**: `ContractPage`
- **Error**: `ApiException<GetApiContractsV1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiContractsV1Request` | `src/Password1/Requests/Contracts/GetApiContractsV1Request.cs` |
| `ContractPage` | `src/Password1/Models/ContractPage.cs` |
| `GetApiContractsV1Error` | `src/Password1/Errors/GetApiContractsV1Error.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### GetApiContractsV1ById

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Contracts.Read`)
- **Signature**: `GetApiContractsV1ById(GetApiContractsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Contract`
- **Error**: `ApiException<GetApiContractsV1ByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiContractsV1ByIdRequest` | `src/Password1/Requests/Contracts/GetApiContractsV1ByIdRequest.cs` |
| `Contract` | `src/Password1/Models/Contract.cs` |
| `GetApiContractsV1ByIdError` | `src/Password1/Errors/GetApiContractsV1ByIdError.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

### PutApiContractsV1

- **Server group**: `DefaultSaaSManagerApplicationsApi`
- **Auth**: `options.Oauth2AuthorizationCode` OR `options.Oauth2ClientCredentials` (scopes: `Contracts.Write`)
- **Signature**: `PutApiContractsV1(PutApiContractsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Contract`
- **Error**: `ApiException<PutApiContractsV1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorSaaSManagerApplicationsApi([NotNullWhen(true)] out ErrorSaaSManagerApplicationsApi? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApiContractsV1Request` | `src/Password1/Requests/Contracts/PutApiContractsV1Request.cs` |
| `Contract` | `src/Password1/Models/Contract.cs` |
| `PutApiContractsV1Error` | `src/Password1/Errors/PutApiContractsV1Error.cs` |
| `ErrorSaaSManagerApplicationsApi` | `src/Password1/Models/ErrorSaaSManagerApplicationsApi.cs` |

