<!-- Generated file — do not edit; regenerated with the SDK. -->

# Health — operations

Accessor: `client.Health` · Source: `src/Password1/Api/Health.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHeartbeat

- **Server group**: `Secondary1PasswordConnectHealthApi`
- **Signature**: `GetHeartbeat(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Error**: `ApiException<RawError>` — **Case B**

### GetServerHealth

- **Server group**: `Secondary1PasswordConnectHealthApi`
- **Signature**: `GetServerHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `HealthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `HealthResponse` | `src/Password1/Models/HealthResponse.cs` |

