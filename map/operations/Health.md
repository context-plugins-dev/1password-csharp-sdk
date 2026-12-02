<!-- Generated file — do not edit; regenerated with the SDK. -->

# Health — operations

Accessor: `client.Health` · Source: `src/Password1/Api/Health.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHealth

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Signature**: `GetHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ServerHealth`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ServerHealth` | `src/Password1/Models/ServerHealth.cs` |

### GetHeartbeat

- **Server group**: `Default1PasswordConnectServerActivityApi`
- **Signature**: `GetHeartbeat(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Error**: `ApiException<RawError>` — **Case B**

