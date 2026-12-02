<!-- Generated file — do not edit; regenerated with the SDK. -->

# Items — operations

Accessor: `client.Items` · Source: `src/Password1/Api/Items.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateItem

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `CreateItem(CreateItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `Body`
- **Returns**: `FullItem`
- **Error**: `ApiException<CreateItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [400, 401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateItemRequest` | `src/Password1/Requests/Items/CreateItemRequest.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `CreateItemError` | `src/Password1/Errors/CreateItemError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

### DeleteItem

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `DeleteItem(DeleteItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteItemRequest` | `src/Password1/Requests/Items/DeleteItemRequest.cs` |
| `DeleteItemError` | `src/Password1/Errors/DeleteItemError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

### GetItemById

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `GetItemById(GetItemByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Returns**: `FullItem`
- **Error**: `ApiException<GetItemByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetItemByIdRequest` | `src/Password1/Requests/Items/GetItemByIdRequest.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `GetItemByIdError` | `src/Password1/Errors/GetItemByIdError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

### ListItems

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `ListItems(ListItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`
- **Query params (wire ← C#)**: `filter` ← `Filter`
- **Returns**: `IReadOnlyList<Item1PasswordConnectServerItemsApi>`
- **Error**: `ApiException<ListItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListItemsRequest` | `src/Password1/Requests/Items/ListItemsRequest.cs` |
| `Item1PasswordConnectServerItemsApi` | `src/Password1/Models/Item1PasswordConnectServerItemsApi.cs` |
| `ListItemsError` | `src/Password1/Errors/ListItemsError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

### PatchItem

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `PatchItem(PatchItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`, `Body`
- **Returns**: `FullItem`
- **Error**: `ApiException<PatchItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [400, 401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchItemRequest` | `src/Password1/Requests/Items/PatchItemRequest.cs` |
| `JsonPatch` | `src/Password1/Models/JsonPatch.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `PatchItemError` | `src/Password1/Errors/PatchItemError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

### ReplaceItem

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `ReplaceItem(ReplaceItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`, `Body`
- **Returns**: `FullItem`
- **Error**: `ApiException<ReplaceItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [400, 401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReplaceItemRequest` | `src/Password1/Requests/Items/ReplaceItemRequest.cs` |
| `FullItem` | `src/Password1/Models/FullItem.cs` |
| `ReplaceItemError` | `src/Password1/Errors/ReplaceItemError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

