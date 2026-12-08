<!-- Generated file — do not edit; regenerated with the SDK. -->

# Items — operations

Accessor: `client.Items` · Source: `src/Password1/Api/Items.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateItem

- **Server group**: `Default1PasswordConnectActivityApi`
- **Signature**: `CreateItem(CreateItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `Body`
- **Returns**: `FullItem`
- **Error**: `ApiException<CreateItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [400, 401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateItemRequest` | `src/Password1/Requests/Items/CreateItemRequest.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `CreateItemError` | `src/Password1/Errors/CreateItemError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

### CreateVaultItem

- **Server group**: `Default1PasswordConnectActivityApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `CreateVaultItem(CreateVaultItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`
- **Returns**: `FullItem`
- **Error**: `ApiException<CreateVaultItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVaultItemRequest` | `src/Password1/Requests/Items/CreateVaultItemRequest.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `CreateVaultItemError` | `src/Password1/Errors/CreateVaultItemError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### DeleteItem

- **Server group**: `Default1PasswordConnectActivityApi`
- **Signature**: `DeleteItem(DeleteItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteItemRequest` | `src/Password1/Requests/Items/DeleteItemRequest.cs` |
| `DeleteItemError` | `src/Password1/Errors/DeleteItemError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

### DeleteVaultItem

- **Server group**: `Default1PasswordConnectActivityApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `DeleteVaultItem(DeleteVaultItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteVaultItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVaultItemRequest` | `src/Password1/Requests/Items/DeleteVaultItemRequest.cs` |
| `DeleteVaultItemError` | `src/Password1/Errors/DeleteVaultItemError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### GetItemById

- **Server group**: `Default1PasswordConnectActivityApi`
- **Signature**: `GetItemById(GetItemByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Returns**: `FullItem`
- **Error**: `ApiException<GetItemByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetItemByIdRequest` | `src/Password1/Requests/Items/GetItemByIdRequest.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `GetItemByIdError` | `src/Password1/Errors/GetItemByIdError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

### GetVaultItemById

- **Server group**: `Default1PasswordConnectActivityApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `GetVaultItemById(GetVaultItemByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Returns**: `FullItem`
- **Error**: `ApiException<GetVaultItemByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVaultItemByIdRequest` | `src/Password1/Requests/Items/GetVaultItemByIdRequest.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `GetVaultItemByIdError` | `src/Password1/Errors/GetVaultItemByIdError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### GetVaultItems

- **Server group**: `Default1PasswordConnectActivityApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `GetVaultItems(GetVaultItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`
- **Query params (wire ← C#)**: `filter` ← `Filter`
- **Returns**: `IReadOnlyList<Item1PasswordConnectItemsApi>`
- **Error**: `ApiException<GetVaultItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVaultItemsRequest` | `src/Password1/Requests/Items/GetVaultItemsRequest.cs` |
| `Item1PasswordConnectItemsApi` | `src/Password1/Models/Item1PasswordConnectItemsApi.cs` |
| `GetVaultItemsError` | `src/Password1/Errors/GetVaultItemsError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### ListItems

- **Server group**: `Default1PasswordConnectActivityApi`
- **Signature**: `ListItems(ListItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`
- **Query params (wire ← C#)**: `filter` ← `Filter`
- **Returns**: `IReadOnlyList<Item1PasswordConnectItemsApi>`
- **Error**: `ApiException<ListItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListItemsRequest` | `src/Password1/Requests/Items/ListItemsRequest.cs` |
| `Item1PasswordConnectItemsApi` | `src/Password1/Models/Item1PasswordConnectItemsApi.cs` |
| `ListItemsError` | `src/Password1/Errors/ListItemsError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

### PatchItem

- **Server group**: `Default1PasswordConnectActivityApi`
- **Signature**: `PatchItem(PatchItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`, `Body`
- **Returns**: `FullItem`
- **Error**: `ApiException<PatchItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [400, 401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchItemRequest` | `src/Password1/Requests/Items/PatchItemRequest.cs` |
| `JsonPatch` | `src/Password1/Models/JsonPatch.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `PatchItemError` | `src/Password1/Errors/PatchItemError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

### PatchVaultItem

- **Server group**: `Default1PasswordConnectActivityApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `PatchVaultItem(PatchVaultItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Returns**: `FullItem`
- **Error**: `ApiException<PatchVaultItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchVaultItemRequest` | `src/Password1/Requests/Items/PatchVaultItemRequest.cs` |
| `Patch` | `src/Password1/Models/Patch.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `PatchVaultItemError` | `src/Password1/Errors/PatchVaultItemError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### ReplaceItem

- **Server group**: `Default1PasswordConnectActivityApi`
- **Signature**: `ReplaceItem(ReplaceItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`, `Body`
- **Returns**: `FullItem`
- **Error**: `ApiException<ReplaceItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [400, 401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReplaceItemRequest` | `src/Password1/Requests/Items/ReplaceItemRequest.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `ReplaceItemError` | `src/Password1/Errors/ReplaceItemError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

### UpdateVaultItem

- **Server group**: `Default1PasswordConnectActivityApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `UpdateVaultItem(UpdateVaultItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Returns**: `FullItem`
- **Error**: `ApiException<UpdateVaultItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateVaultItemRequest` | `src/Password1/Requests/Items/UpdateVaultItemRequest.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `UpdateVaultItemError` | `src/Password1/Errors/UpdateVaultItemError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

