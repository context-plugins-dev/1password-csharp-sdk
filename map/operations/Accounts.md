<!-- Generated file — do not edit; regenerated with the SDK. -->

# Accounts — operations

Accessor: `client.Accounts` · Source: `src/Password1/Api/Accounts.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePartnerAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `CreatePartnerAccount(CreatePartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Account`
- **Error**: `ApiException<CreatePartnerAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePartnerAccountRequest` | `src/Password1/Requests/Accounts/CreatePartnerAccountRequest.cs` |
| `CreateAccountRequest` | `src/Password1/Models/CreateAccountRequest.cs` |
| `Account` | `src/Password1/Models/Account.cs` |
| `CreatePartnerAccountError` | `src/Password1/Errors/CreatePartnerAccountError.cs` |
| `Error` | `src/Password1/Models/Error.cs` |

### DeletePartnerAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `DeletePartnerAccount(DeletePartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountUid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeletePartnerAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePartnerAccountRequest` | `src/Password1/Requests/Accounts/DeletePartnerAccountRequest.cs` |
| `DeletePartnerAccountError` | `src/Password1/Errors/DeletePartnerAccountError.cs` |
| `Error` | `src/Password1/Models/Error.cs` |

### GetPartnerAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `GetPartnerAccount(GetPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountUid`
- **Returns**: `Account`
- **Error**: `ApiException<GetPartnerAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPartnerAccountRequest` | `src/Password1/Requests/Accounts/GetPartnerAccountRequest.cs` |
| `Account` | `src/Password1/Models/Account.cs` |
| `GetPartnerAccountError` | `src/Password1/Errors/GetPartnerAccountError.cs` |
| `Error` | `src/Password1/Models/Error.cs` |

### UpdatePartnerAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdatePartnerAccount(UpdatePartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountUid`, `Body`
- **Returns**: `Account`
- **Error**: `ApiException<UpdatePartnerAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePartnerAccountRequest` | `src/Password1/Requests/Accounts/UpdatePartnerAccountRequest.cs` |
| `UpdateAccountRequest` | `src/Password1/Models/UpdateAccountRequest.cs` |
| `Account` | `src/Password1/Models/Account.cs` |
| `UpdatePartnerAccountError` | `src/Password1/Errors/UpdatePartnerAccountError.cs` |
| `Error` | `src/Password1/Models/Error.cs` |

