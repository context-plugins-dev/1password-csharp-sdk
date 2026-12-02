<!-- Generated file — do not edit; regenerated with the SDK. -->

# Files — operations

Accessor: `client.Files` · Source: `src/Password1/Api/Files.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetFileById

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `GetFileById(GetFileByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`, `FileUuid`
- **Query params (wire ← C#)**: `inline_files` ← `InlineFiles`
- **Returns**: `File`
- **Error**: `ApiException<GetFileByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFileByIdRequest` | `src/Password1/Requests/Files/GetFileByIdRequest.cs` |
| `File` | `src/Password1/Models/File.cs` |
| `GetFileByIdError` | `src/Password1/Errors/GetFileByIdError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

### GetFileContent

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `GetFileContent(GetFileContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`, `FileUuid`
- **Returns**: `BinaryContent`
- **Error**: `ApiException<GetFileContentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFileContentRequest` | `src/Password1/Requests/Files/GetFileContentRequest.cs` |
| `GetFileContentError` | `src/Password1/Errors/GetFileContentError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

### ListFiles

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Auth**: `options.BearerAuth1PasswordConnectServerActivityApi`
- **Signature**: `ListFiles(ListFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Query params (wire ← C#)**: `inline_files` ← `InlineFiles`
- **Returns**: `IReadOnlyList<File>`
- **Error**: `ApiException<ListFilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectServerActivityApi([NotNullWhen(true)] out Error1PasswordConnectServerActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFilesRequest` | `src/Password1/Requests/Files/ListFilesRequest.cs` |
| `File` | `src/Password1/Models/File.cs` |
| `ListFilesError` | `src/Password1/Errors/ListFilesError.cs` |
| `Error1PasswordConnectServerActivityApi` | `src/Password1/Models/Error1PasswordConnectServerActivityApi.cs` |

