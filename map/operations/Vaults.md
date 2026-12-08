<!-- Generated file — do not edit; regenerated with the SDK. -->

# Vaults — operations

Accessor: `client.Vaults` · Source: `src/Password1/Api/Vaults.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetVaultById

- **Server group**: `Secondary1PasswordConnectHealthApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `GetVaultById(GetVaultByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`
- **Returns**: `Vault1PasswordConnectServerVaultsApi`
- **Error**: `ApiException<GetVaultByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVaultByIdRequest` | `src/Password1/Requests/Vaults/GetVaultByIdRequest.cs` |
| `Vault1PasswordConnectServerVaultsApi` | `src/Password1/Models/Vault1PasswordConnectServerVaultsApi.cs` |
| `GetVaultByIdError` | `src/Password1/Errors/GetVaultByIdError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

### GetVaultById1

- **Server group**: `Secondary1PasswordConnectHealthApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `GetVaultById1(GetVaultById1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`
- **Returns**: `Vault1PasswordConnectServerVaultsApi`
- **Error**: `ApiException<GetVaultById1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVaultById1Request` | `src/Password1/Requests/Vaults/GetVaultById1Request.cs` |
| `Vault1PasswordConnectServerVaultsApi` | `src/Password1/Models/Vault1PasswordConnectServerVaultsApi.cs` |
| `GetVaultById1Error` | `src/Password1/Errors/GetVaultById1Error.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### GetVaults

- **Server group**: `Secondary1PasswordConnectHealthApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `GetVaults(GetVaultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`
- **Returns**: `IReadOnlyList<Vault1PasswordConnectServerVaultsApi>`
- **Error**: `ApiException<GetVaultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVaultsRequest` | `src/Password1/Requests/Vaults/GetVaultsRequest.cs` |
| `Vault1PasswordConnectServerVaultsApi` | `src/Password1/Models/Vault1PasswordConnectServerVaultsApi.cs` |
| `GetVaultsError` | `src/Password1/Errors/GetVaultsError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### ListVaults

- **Server group**: `Secondary1PasswordConnectHealthApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `ListVaults(ListVaultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`
- **Returns**: `IReadOnlyList<Vault1PasswordConnectServerVaultsApi>`
- **Error**: `ApiException<ListVaultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVaultsRequest` | `src/Password1/Requests/Vaults/ListVaultsRequest.cs` |
| `Vault1PasswordConnectServerVaultsApi` | `src/Password1/Models/Vault1PasswordConnectServerVaultsApi.cs` |
| `ListVaultsError` | `src/Password1/Errors/ListVaultsError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

