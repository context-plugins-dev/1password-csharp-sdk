<!-- Generated file — do not edit; regenerated with the SDK. -->

# Files — operations

Accessor: `client.Files` · Source: `src/Password1/Api/Files.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DownloadFileById

- **Server group**: `Default1PasswordConnectActivityApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `DownloadFileById(DownloadFileByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`, `FileUuid`
- **Returns**: `BinaryContent`
- **Error**: `ApiException<DownloadFileByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DownloadFileByIdRequest` | `src/Password1/Requests/Files/DownloadFileByIdRequest.cs` |
| `DownloadFileByIdError` | `src/Password1/Errors/DownloadFileByIdError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### GetDetailsOfFileById

- **Server group**: `Default1PasswordConnectActivityApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `GetDetailsOfFileById(GetDetailsOfFileByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`, `FileUuid`
- **Query params (wire ← C#)**: `inline_files` ← `InlineFiles`
- **Returns**: `File`
- **Error**: `ApiException<GetDetailsOfFileByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 404, 413] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDetailsOfFileByIdRequest` | `src/Password1/Requests/Files/GetDetailsOfFileByIdRequest.cs` |
| `File` | `src/Password1/Models/File.cs` |
| `GetDetailsOfFileByIdError` | `src/Password1/Errors/GetDetailsOfFileByIdError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### GetFileById

- **Server group**: `Default1PasswordConnectActivityApi`
- **Signature**: `GetFileById(GetFileByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`, `FileUuid`
- **Query params (wire ← C#)**: `inline_files` ← `InlineFiles`
- **Returns**: `File`
- **Error**: `ApiException<GetFileByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFileByIdRequest` | `src/Password1/Requests/Files/GetFileByIdRequest.cs` |
| `File` | `src/Password1/Models/File.cs` |
| `GetFileByIdError` | `src/Password1/Errors/GetFileByIdError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

### GetFileContent

- **Server group**: `Default1PasswordConnectActivityApi`
- **Signature**: `GetFileContent(GetFileContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`, `FileUuid`
- **Returns**: `BinaryContent`
- **Error**: `ApiException<GetFileContentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFileContentRequest` | `src/Password1/Requests/Files/GetFileContentRequest.cs` |
| `GetFileContentError` | `src/Password1/Errors/GetFileContentError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

### GetItemFiles

- **Server group**: `Default1PasswordConnectActivityApi`
- **Auth**: `options.ConnectToken`
- **Signature**: `GetItemFiles(GetItemFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Query params (wire ← C#)**: `inline_files` ← `InlineFiles`
- **Returns**: `IReadOnlyList<File>`
- **Error**: `ApiException<GetItemFilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 413] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetItemFilesRequest` | `src/Password1/Requests/Files/GetItemFilesRequest.cs` |
| `File` | `src/Password1/Models/File.cs` |
| `GetItemFilesError` | `src/Password1/Errors/GetItemFilesError.cs` |
| `ErrorResponseModel` | `src/Password1/Models/ErrorResponseModel.cs` |

### ListFiles

- **Server group**: `Default1PasswordConnectActivityApi`
- **Signature**: `ListFiles(ListFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VaultUuid`, `ItemUuid`
- **Query params (wire ← C#)**: `inline_files` ← `InlineFiles`
- **Returns**: `IReadOnlyList<File>`
- **Error**: `ApiException<ListFilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError1PasswordConnectActivityApi([NotNullWhen(true)] out Error1PasswordConnectActivityApi? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFilesRequest` | `src/Password1/Requests/Files/ListFilesRequest.cs` |
| `File` | `src/Password1/Models/File.cs` |
| `ListFilesError` | `src/Password1/Errors/ListFilesError.cs` |
| `Error1PasswordConnectActivityApi` | `src/Password1/Models/Error1PasswordConnectActivityApi.cs` |

