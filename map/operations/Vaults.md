<!-- Generated file — do not edit; regenerated with the SDK. -->

# Vaults — operations

Accessor: `client.Vaults` · Source: `src/Password1/Api/Vaults.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetVaultById

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `GetVaultById(GetVaultByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`
- **Returns**: `Vault`
- **Error**: `ApiException<GetVaultByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVaultByIdRequest` | `src/Password1/Requests/Vaults/GetVaultByIdRequest.cs` |
| `Vault` | `src/Password1/Models/Vault.cs` |
| `GetVaultByIdError` | `src/Password1/Errors/GetVaultByIdError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

### ListVaults

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `ListVaults(ListVaultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filter` ← `Filter`
- **Returns**: `IReadOnlyList<Vault>`
- **Error**: `ApiException<ListVaultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVaultsRequest` | `src/Password1/Requests/Vaults/ListVaultsRequest.cs` |
| `Vault` | `src/Password1/Models/Vault.cs` |
| `ListVaultsError` | `src/Password1/Errors/ListVaultsError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

