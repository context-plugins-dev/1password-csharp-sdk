# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [Password1Client](src/Password1/Password1Client.cs)

## Accounts

> Source: [Accounts](src/Password1/Api/Accounts.cs)

<details>
<summary><code>Task&lt;Account&gt; CreatePartnerAccount(CreatePartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new third-party partner billing account for a customer through the partner billing service. Returns the activation token used to create a partner billing link for the customer to complete provisioning. Append the activation token to a 1Password partnership redemption link to create the customer's partner billing link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.CreatePartnerAccount(new CreatePartnerAccountRequest
    {
        Body = new CreateAccountRequest
        {
            AccountUid = "some example string",
            AccountType = AccountTypeCreateAccountRequest.I,
            Domain = "some example string",
        },
    });
    // TODO: Handle 'response' of type Account
}
catch (ApiException<CreatePartnerAccountError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePartnerAccountRequest](src/Password1/Requests/Accounts/CreatePartnerAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Account](src/Password1/Models/Account.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[CreatePartnerAccountError](src/Password1/Errors/CreatePartnerAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePartnerAccount(DeletePartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates and removes a customer's third-party billing account from the partner billing service. After deletion, GET requests will no longer return account information for the customer account UID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Accounts.DeletePartnerAccount(new DeletePartnerAccountRequest { AccountUid = "some example string" });
}
catch (ApiException<DeletePartnerAccountError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePartnerAccountRequest](src/Password1/Requests/Accounts/DeletePartnerAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[DeletePartnerAccountError](src/Password1/Errors/DeletePartnerAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Account&gt; GetPartnerAccount(GetPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details about a customer's partner billing account, including the account type, domain, status, activation token, and scheduled end date if applicable.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.GetPartnerAccount(new GetPartnerAccountRequest
    {
        AccountUid = "some example string",
    });
    // TODO: Handle 'response' of type Account
}
catch (ApiException<GetPartnerAccountError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPartnerAccountRequest](src/Password1/Requests/Accounts/GetPartnerAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Account](src/Password1/Models/Account.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetPartnerAccountError](src/Password1/Errors/GetPartnerAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Account&gt; UpdatePartnerAccount(UpdatePartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the date and time a customer's billing account is scheduled to be removed from the partner billing service. Use this endpoint to extend or shorten the billing period for a customer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.UpdatePartnerAccount(new UpdatePartnerAccountRequest
    {
        AccountUid = "some example string",
        Body = new UpdateAccountRequest(),
    });
    // TODO: Handle 'response' of type Account
}
catch (ApiException<UpdatePartnerAccountError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePartnerAccountRequest](src/Password1/Requests/Accounts/UpdatePartnerAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Account](src/Password1/Models/Account.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[UpdatePartnerAccountError](src/Password1/Errors/UpdatePartnerAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Activity

> Source: [Activity](src/Password1/Api/Activity.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ApiRequestModel&gt;&gt; GetApiActivity(GetApiActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Activity.GetApiActivity(new GetApiActivityRequest { Limit = 10, Offset = 50 });
    // TODO: Handle 'response' of type IReadOnlyList<ApiRequestModel>
}
catch (ApiException<GetApiActivityError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiActivityRequest](src/Password1/Requests/Activity/GetApiActivityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ApiRequestModel](src/Password1/Models/ApiRequestModel.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiActivityError](src/Password1/Errors/GetApiActivityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ApiRequestModel&gt;&gt; ListActivity(ListActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of API requests that have been made to the Connect server. Each activity entry includes the request method, path, timestamp, and result status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Activity.ListActivity(new ListActivityRequest());
    // TODO: Handle 'response' of type IReadOnlyList<ApiRequestModel>
}
catch (ApiException<ListActivityError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListActivityRequest](src/Password1/Requests/Activity/ListActivityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ApiRequestModel](src/Password1/Models/ApiRequestModel.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[ListActivityError](src/Password1/Errors/ListActivityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Applications

> Source: [Applications](src/Password1/Api/Applications.cs)

<details>
<summary><code>Task&lt;CustomerAppPage&gt; GetApiAppsV1(GetApiAppsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the applications in your organization. Use `filter` and
`q` to narrow the results, and follow the `next` link (also provided in the
`link` response header) to page through large result sets.

**Required scope:** `Apps.Read` (Read-only access to applications)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetApiAppsV1(new GetApiAppsV1Request());
    // TODO: Handle 'response' of type CustomerAppPage
}
catch (ApiException<GetApiAppsV1Error> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiAppsV1Request](src/Password1/Requests/Applications/GetApiAppsV1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomerAppPage](src/Password1/Models/CustomerAppPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiAppsV1Error](src/Password1/Errors/GetApiAppsV1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;App&gt; GetApiAppsV1ByAppId(GetApiAppsV1ByAppIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches a single application (a managed SaaS app in your organization) by its ID.

**Required scope:** `Apps.Read` (Read-only access to applications)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetApiAppsV1ByAppId(new GetApiAppsV1ByAppIdRequest
    {
        AppId = "some example string",
    });
    // TODO: Handle 'response' of type App
}
catch (ApiException<GetApiAppsV1ByAppIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiAppsV1ByAppIdRequest](src/Password1/Requests/Applications/GetApiAppsV1ByAppIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[App](src/Password1/Models/App.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiAppsV1ByAppIdError](src/Password1/Errors/GetApiAppsV1ByAppIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomerAppUserPage&gt; GetApiAppsV1ByAppIdUsers(GetApiAppsV1ByAppIdUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the accounts (users) on a given application. Follow the
`next` link to page through large result sets.

**Required scope:** `Apps.Users.Read` (Read-only access to application accounts)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetApiAppsV1ByAppIdUsers(new GetApiAppsV1ByAppIdUsersRequest
    {
        AppId = "some example string",
    });
    // TODO: Handle 'response' of type CustomerAppUserPage
}
catch (ApiException<GetApiAppsV1ByAppIdUsersError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiAppsV1ByAppIdUsersRequest](src/Password1/Requests/Applications/GetApiAppsV1ByAppIdUsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomerAppUserPage](src/Password1/Models/CustomerAppUserPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiAppsV1ByAppIdUsersError](src/Password1/Errors/GetApiAppsV1ByAppIdUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;HierarchicalTag&gt; GetApiAppsV1Categories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the application category tags as a nested hierarchy.

**Required scope:** `Apps.Read` (Read-only access to applications)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetApiAppsV1Categories();
    // TODO: Handle 'response' of type HierarchicalTag
}
catch (ApiException<GetApiAppsV1CategoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[HierarchicalTag](src/Password1/Models/HierarchicalTag.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiAppsV1CategoriesError](src/Password1/Errors/GetApiAppsV1CategoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomerAppFieldPage&gt; GetApiAppsV1Customfields(GetApiAppsV1CustomfieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the application custom fields defined for your organization. Use the field
`lookupKey` values as the keys of the `customFields` object when creating or
updating an application.

**Required scope:** `Apps.Read` (Read-only access to applications)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetApiAppsV1Customfields(new GetApiAppsV1CustomfieldsRequest());
    // TODO: Handle 'response' of type CustomerAppFieldPage
}
catch (ApiException<GetApiAppsV1CustomfieldsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiAppsV1CustomfieldsRequest](src/Password1/Requests/Applications/GetApiAppsV1CustomfieldsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomerAppFieldPage](src/Password1/Models/CustomerAppFieldPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiAppsV1CustomfieldsError](src/Password1/Errors/GetApiAppsV1CustomfieldsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;App&gt; PatchApiAppsV1ById(PatchApiAppsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially updates an application: only the fields present in the request body are changed.
Omitting a field leaves it untouched, whereas sending an explicit `null` clears it. At
least one field must be supplied.

**Required scope:** `Apps.Write` (Write access to applications)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.PatchApiAppsV1ById(new PatchApiAppsV1ByIdRequest
    {
        Id = "some example string",
        Body = new AppPatch { InstanceName = "EMEA Sales", Status = StatusAppPatch.Accepted },
    });
    // TODO: Handle 'response' of type App
}
catch (ApiException<PatchApiAppsV1ByIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchApiAppsV1ByIdRequest](src/Password1/Requests/Applications/PatchApiAppsV1ByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[App](src/Password1/Models/App.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PatchApiAppsV1ByIdError](src/Password1/Errors/PatchApiAppsV1ByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;App&gt; PostApiAppsV1(PostApiAppsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a managed application to your organization. Identify the underlying app with either
`globalAppId` or `globalAppName` (exactly one is required). When supplying a name
that does not match an app in the global catalog, supply `vendorName` and a new local
vendor is created. Returns 409 if the application already exists.

**Required scope:** `Apps.Write` (Write access to applications)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.PostApiAppsV1(new PostApiAppsV1Request
    {
        Body = new AppPost { GlobalAppName = "Zoom", InstanceName = "Sales", Status = StatusAppPost.Managed },
    });
    // TODO: Handle 'response' of type App
}
catch (ApiException<PostApiAppsV1Error> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostApiAppsV1Request](src/Password1/Requests/Applications/PostApiAppsV1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[App](src/Password1/Models/App.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PostApiAppsV1Error](src/Password1/Errors/PostApiAppsV1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AuditEvents

> Source: [AuditEvents](src/Password1/Api/AuditEvents.cs)

<details>
<summary><code>Task&lt;AuditEventResponse&gt; ListAuditEventsV2(ListAuditEventsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about actions performed by team members within a 1Password account. Each record includes when an action was performed and by whom, along with details about the type and object of the action. The request must include either a cursor from a previous response or a ResetCursor object with a start time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuditEvents.ListAuditEventsV2(new ListAuditEventsV2Request
    {
        Body = new EventRequest(),
    });
    // TODO: Handle 'response' of type AuditEventResponse
}
catch (ApiException<ListAuditEventsV2Error> ex)
{
    if (ex.Error.TryGetError1PasswordEventsAuditEventsApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordEventsAuditEventsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditEventsV2Request](src/Password1/Requests/AuditEvents/ListAuditEventsV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuditEventResponse](src/Password1/Models/AuditEventResponse.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[ListAuditEventsV2Error](src/Password1/Errors/ListAuditEventsV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AuditLog

> Source: [AuditLog](src/Password1/Api/AuditLog.cs)

<details>
<summary><code>Task&lt;LogEvents&gt; GetApiAuditV1Logs(GetApiAuditV1LogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns audit log events for your organization, oldest first.

The audit log is a continuous, append-only stream. Pagination is cursor-based but differs
from the rest of the SaaS Manager API: the response's `next` field (and the `link` response
header, `rel="next"`) always returns a cursor URL — even on the last page — so you can keep
following it to receive new events as they are written. Page until no further `results` are
returned, then poll the same `next` URL periodically to pick up new events.

Narrow results with `since`/`until` (a time window — by default the last 7 days),
a SCIM-style `filter` (all operators except `[ ]`), or a free-text `q` query (matches the
actor/target name, target email, and exactly matches event ID, event type, target ID and
target type). Use `sortOrder=DESCENDING` to return newest events first. `limit` defaults to
100 (maximum 1000).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuditLog.GetApiAuditV1Logs(new GetApiAuditV1LogsRequest());
    // TODO: Handle 'response' of type LogEvents
}
catch (ApiException<GetApiAuditV1LogsError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiAuditV1LogsRequest](src/Password1/Requests/AuditLog/GetApiAuditV1LogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LogEvents](src/Password1/Models/LogEvents.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiAuditV1LogsError](src/Password1/Errors/GetApiAuditV1LogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AuthenticationApi

> Source: [AuthenticationApi](src/Password1/Api/AuthenticationApi.cs)

<details>
<summary><code>Task GetConnectAuthorize(GetConnectAuthorizeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Redirects the user to the SaaS Manager consent screen. After the user consents, the browser is redirected back to `redirect_uri` with a `code` (and `state`) query parameter, which you then exchange for a token at `/connect/token`. This is a browser-redirect endpoint, not a JSON API call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AuthenticationApi.GetConnectAuthorize(new GetConnectAuthorizeRequest
    {
        ResponseType = "some example string",
        ClientId = "some example string",
        RedirectUri = "some example string",
        Scope = "some example string",
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectAuthorizeRequest](src/Password1/Requests/AuthenticationApi/GetConnectAuthorizeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Password1/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TokenResponse&gt; PostConnectToken(PostConnectTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exchanges client credentials (or an authorization code / refresh token) for an access token. The client ID and secret are sent via HTTP Basic authentication. The body is `application/x-www-form-urlencoded`.

- **Client Credentials:** `grant_type=client_credentials` (optional `scope`).
- **Authorization Code:** `grant_type=authorization_code` with `code` and `redirect_uri`.
- **Refresh:** `grant_type=refresh_token` with `refresh_token` (requires the `offline_access` scope).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuthenticationApi.PostConnectToken(new PostConnectTokenRequest
    {
        GrantType = GrantType.ClientCredentials,
    });
    // TODO: Handle 'response' of type TokenResponse
}
catch (ApiException<PostConnectTokenError> ex)
{
    if (ex.Error.TryGetConnectToken400ErrorPostConnectToken(out var error))
    {
        // TODO: Handle 'error' of type ConnectToken400ErrorPostConnectToken
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostConnectTokenRequest](src/Password1/Requests/AuthenticationApi/PostConnectTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TokenResponse](src/Password1/Models/TokenResponse.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PostConnectTokenError](src/Password1/Errors/PostConnectTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Contracts

> Source: [Contracts](src/Password1/Api/Contracts.cs)

<details>
<summary><code>Task DeleteApiContractsV1ById(DeleteApiContractsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a contract by its SaaS Manager ID or by your own external ID.

**Required scope:** `Contracts.Write` (Write access to contracts)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Contracts.DeleteApiContractsV1ById(new DeleteApiContractsV1ByIdRequest { Id = "some example string" });
}
catch (ApiException<DeleteApiContractsV1ByIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApiContractsV1ByIdRequest](src/Password1/Requests/Contracts/DeleteApiContractsV1ByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[DeleteApiContractsV1ByIdError](src/Password1/Errors/DeleteApiContractsV1ByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContractPage&gt; GetApiContractsV1(GetApiContractsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the contracts in your organization. Use `filter` and
`q` to narrow the results, and follow the `next` link (also provided in the
`link` response header) to page through large result sets.

**Required scope:** `Contracts.Read` (Read-only access to contracts)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contracts.GetApiContractsV1(new GetApiContractsV1Request());
    // TODO: Handle 'response' of type ContractPage
}
catch (ApiException<GetApiContractsV1Error> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiContractsV1Request](src/Password1/Requests/Contracts/GetApiContractsV1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContractPage](src/Password1/Models/ContractPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiContractsV1Error](src/Password1/Errors/GetApiContractsV1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Contract&gt; GetApiContractsV1ById(GetApiContractsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches a single contract by its SaaS Manager ID or by your own external ID.

**Required scope:** `Contracts.Read` (Read-only access to contracts)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contracts.GetApiContractsV1ById(new GetApiContractsV1ByIdRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type Contract
}
catch (ApiException<GetApiContractsV1ByIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiContractsV1ByIdRequest](src/Password1/Requests/Contracts/GetApiContractsV1ByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Contract](src/Password1/Models/Contract.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiContractsV1ByIdError](src/Password1/Errors/GetApiContractsV1ByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Contract&gt; PutApiContractsV1(PutApiContractsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a contract, or updates an existing one matched by its `id` or your own
`externalId`. Either all line items carry an `externalId` or none do. Set the
business owner with `businessOwnerEmail`.

**Required scope:** `Contracts.Write` (Write access to contracts)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contracts.PutApiContractsV1(new PutApiContractsV1Request { Body = new Contract() });
    // TODO: Handle 'response' of type Contract
}
catch (ApiException<PutApiContractsV1Error> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApiContractsV1Request](src/Password1/Requests/Contracts/PutApiContractsV1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Contract](src/Password1/Models/Contract.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PutApiContractsV1Error](src/Password1/Errors/PutApiContractsV1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Devices

> Source: [Devices](src/Password1/Api/Devices.cs)

<details>
<summary><code>Task DeleteApiAssetsV1ById(DeleteApiAssetsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the device with the given SaaS Manager ID.

**Required scope:** `Assets.Write` (Write access to devices)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Devices.DeleteApiAssetsV1ById(new DeleteApiAssetsV1ByIdRequest { Id = "some example string" });
}
catch (ApiException<DeleteApiAssetsV1ByIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApiAssetsV1ByIdRequest](src/Password1/Requests/Devices/DeleteApiAssetsV1ByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[DeleteApiAssetsV1ByIdError](src/Password1/Errors/DeleteApiAssetsV1ByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DevicePage&gt; GetApiAssetsV1(GetApiAssetsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the devices in your organization. Use `filter` and
`q` to narrow the results, and follow the `next` link (also provided in the
`link` response header) to page through large result sets.

**Required scope:** `Assets.Read` (Read-only access to devices)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devices.GetApiAssetsV1(new GetApiAssetsV1Request());
    // TODO: Handle 'response' of type DevicePage
}
catch (ApiException<GetApiAssetsV1Error> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiAssetsV1Request](src/Password1/Requests/Devices/GetApiAssetsV1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DevicePage](src/Password1/Models/DevicePage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiAssetsV1Error](src/Password1/Errors/GetApiAssetsV1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Device&gt; GetApiAssetsV1ById(GetApiAssetsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches a single device by its SaaS Manager ID.

**Required scope:** `Assets.Read` (Read-only access to devices)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devices.GetApiAssetsV1ById(new GetApiAssetsV1ByIdRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type Device
}
catch (ApiException<GetApiAssetsV1ByIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiAssetsV1ByIdRequest](src/Password1/Requests/Devices/GetApiAssetsV1ByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Device](src/Password1/Models/Device.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiAssetsV1ByIdError](src/Password1/Errors/GetApiAssetsV1ByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeviceCustomFieldPage&gt; GetApiAssetsV1Customfields(GetApiAssetsV1CustomfieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the device custom fields defined for your organization. Use the field
`lookupKey` values as the keys of the `customFields` object when creating or
updating a device.

**Required scope:** `Assets.Read` (Read-only access to devices)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devices.GetApiAssetsV1Customfields(new GetApiAssetsV1CustomfieldsRequest());
    // TODO: Handle 'response' of type DeviceCustomFieldPage
}
catch (ApiException<GetApiAssetsV1CustomfieldsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiAssetsV1CustomfieldsRequest](src/Password1/Requests/Devices/GetApiAssetsV1CustomfieldsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeviceCustomFieldPage](src/Password1/Models/DeviceCustomFieldPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiAssetsV1CustomfieldsError](src/Password1/Errors/GetApiAssetsV1CustomfieldsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Device&gt; PatchApiAssetsV1ById(PatchApiAssetsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially updates a device: only the fields present in the request body are changed. Omitting
a field leaves it untouched, whereas sending an explicit `null` clears it. At least one
field must be supplied.

**Required scope:** `Assets.Write` (Write access to devices)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devices.PatchApiAssetsV1ById(new PatchApiAssetsV1ByIdRequest
    {
        Id = "some example string",
        Body = new DevicePatch
        {
            Status = "Deployed",
            AssignedToEmail = "john.doe@example.com",
            LocationName = "London, UK",
            CustomFields = new Dictionary<string, JsonElement>(),
        },
    });
    // TODO: Handle 'response' of type Device
}
catch (ApiException<PatchApiAssetsV1ByIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchApiAssetsV1ByIdRequest](src/Password1/Requests/Devices/PatchApiAssetsV1ByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Device](src/Password1/Models/Device.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PatchApiAssetsV1ByIdError](src/Password1/Errors/PatchApiAssetsV1ByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Device&gt; PutApiAssetsV1ById(PutApiAssetsV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new device, or fully replaces an existing one when an ID is supplied (in the route
or in the body). When creating, `hardwareVendor` and `modelName` are required.
Assign the device to a person with `assignedToEmail` and to a location with
`locationName` (a location is created if needed). `netPrice` is converted to your
base currency.

**Required scope:** `Assets.Write` (Write access to devices)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devices.PutApiAssetsV1ById(new PutApiAssetsV1ByIdRequest
    {
        Id = "some example string",
        Body = new Device(),
    });
    // TODO: Handle 'response' of type Device
}
catch (ApiException<PutApiAssetsV1ByIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApiAssetsV1ByIdRequest](src/Password1/Requests/Devices/PutApiAssetsV1ByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Device](src/Password1/Models/Device.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PutApiAssetsV1ByIdError](src/Password1/Errors/PutApiAssetsV1ByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Files

> Source: [Files](src/Password1/Api/Files.cs)

<details>
<summary><code>Task&lt;BinaryContent&gt; DownloadFileById(DownloadFileByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.DownloadFileById(new DownloadFileByIdRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ItemUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        FileUuid = "some example string",
    });
    // TODO: Handle 'response' of type BinaryContent
}
catch (ApiException<DownloadFileByIdError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DownloadFileByIdRequest](src/Password1/Requests/Files/DownloadFileByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>BinaryContent</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[DownloadFileByIdError](src/Password1/Errors/DownloadFileByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;File&gt; GetDetailsOfFileById(GetDetailsOfFileByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.GetDetailsOfFileById(new GetDetailsOfFileByIdRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ItemUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        FileUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        InlineFiles = true,
    });
    // TODO: Handle 'response' of type File
}
catch (ApiException<GetDetailsOfFileByIdError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDetailsOfFileByIdRequest](src/Password1/Requests/Files/GetDetailsOfFileByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[File](src/Password1/Models/File.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetDetailsOfFileByIdError](src/Password1/Errors/GetDetailsOfFileByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;File&gt;&gt; GetItemFiles(GetItemFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.GetItemFiles(new GetItemFilesRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ItemUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        InlineFiles = true,
    });
    // TODO: Handle 'response' of type IReadOnlyList<File>
}
catch (ApiException<GetItemFilesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetItemFilesRequest](src/Password1/Requests/Files/GetItemFilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[File](src/Password1/Models/File.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetItemFilesError](src/Password1/Errors/GetItemFilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;File&gt; GetFileById(GetFileByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the metadata for a specific file attached to an item within the specified vault.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.GetFileById(new GetFileByIdRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ItemUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        FileUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type File
}
catch (ApiException<GetFileByIdError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFileByIdRequest](src/Password1/Requests/Files/GetFileByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[File](src/Password1/Models/File.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetFileByIdError](src/Password1/Errors/GetFileByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BinaryContent&gt; GetFileContent(GetFileContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the raw content of a specific file attached to an item within the specified vault. The response is the binary file content.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.GetFileContent(new GetFileContentRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ItemUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        FileUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type BinaryContent
}
catch (ApiException<GetFileContentError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFileContentRequest](src/Password1/Requests/Files/GetFileContentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>BinaryContent</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetFileContentError](src/Password1/Errors/GetFileContentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;File&gt;&gt; ListFiles(ListFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all files attached to the specified item within the given vault. Each file entry includes its unique identifier, name, size, and content path.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.ListFiles(new ListFilesRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ItemUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type IReadOnlyList<File>
}
catch (ApiException<ListFilesError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFilesRequest](src/Password1/Requests/Files/ListFilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[File](src/Password1/Models/File.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[ListFilesError](src/Password1/Errors/ListFilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Health

> Source: [Health](src/Password1/Api/Health.cs)

<details>
<summary><code>Task&lt;string&gt; GetHeartbeat(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Health.GetHeartbeat();
    // TODO: Handle 'response' of type string
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Password1/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;HealthResponse&gt; GetServerHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Health.GetServerHealth();
    // TODO: Handle 'response' of type HealthResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[HealthResponse](src/Password1/Models/HealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Password1/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Introspection

> Source: [Introspection](src/Password1/Api/Introspection.cs)

<details>
<summary><code>Task&lt;TokenIntrospection&gt; IntrospectToken(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the token used for authentication, including its UUID, features, and the account it belongs to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Introspection.IntrospectToken();
    // TODO: Handle 'response' of type TokenIntrospection
}
catch (ApiException<IntrospectTokenError> ex)
{
    if (ex.Error.TryGetError1PasswordEventsAuditEventsApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordEventsAuditEventsApi
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TokenIntrospection](src/Password1/Models/TokenIntrospection.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[IntrospectTokenError](src/Password1/Errors/IntrospectTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ItemUsages

> Source: [ItemUsages](src/Password1/Api/ItemUsages.cs)

<details>
<summary><code>Task&lt;ItemUsageResponse&gt; ListItemUsagesV2(ListItemUsagesV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about items in shared vaults that have been modified, accessed, or used. Each record includes the name and IP address of the user who accessed the item, when the item was accessed, the action performed, the vault where the item is stored, and item details. The request must include either a cursor from a previous response or a ResetCursor object with a start time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ItemUsages.ListItemUsagesV2(new ListItemUsagesV2Request { Body = new EventRequest() });
    // TODO: Handle 'response' of type ItemUsageResponse
}
catch (ApiException<ListItemUsagesV2Error> ex)
{
    if (ex.Error.TryGetError1PasswordEventsAuditEventsApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordEventsAuditEventsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListItemUsagesV2Request](src/Password1/Requests/ItemUsages/ListItemUsagesV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ItemUsageResponse](src/Password1/Models/ItemUsageResponse.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[ListItemUsagesV2Error](src/Password1/Errors/ListItemUsagesV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Items

> Source: [Items](src/Password1/Api/Items.cs)

<details>
<summary><code>Task&lt;FullItem&gt; CreateVaultItem(CreateVaultItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Items.CreateVaultItem(new CreateVaultItemRequest { VaultUuid = "some example string" });
    // TODO: Handle 'response' of type FullItem
}
catch (ApiException<CreateVaultItemError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVaultItemRequest](src/Password1/Requests/Items/CreateVaultItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FullItem](src/Password1/Models/FullItem.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[CreateVaultItemError](src/Password1/Errors/CreateVaultItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteVaultItem(DeleteVaultItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Items.DeleteVaultItem(new DeleteVaultItemRequest
    {
        VaultUuid = "some example string",
        ItemUuid = "some example string",
    });
}
catch (ApiException<DeleteVaultItemError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVaultItemRequest](src/Password1/Requests/Items/DeleteVaultItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[DeleteVaultItemError](src/Password1/Errors/DeleteVaultItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FullItem&gt; GetVaultItemById(GetVaultItemByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Items.GetVaultItemById(new GetVaultItemByIdRequest
    {
        VaultUuid = "some example string",
        ItemUuid = "some example string",
    });
    // TODO: Handle 'response' of type FullItem
}
catch (ApiException<GetVaultItemByIdError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVaultItemByIdRequest](src/Password1/Requests/Items/GetVaultItemByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FullItem](src/Password1/Models/FullItem.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetVaultItemByIdError](src/Password1/Errors/GetVaultItemByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Item1PasswordConnectItemsApi&gt;&gt; GetVaultItems(GetVaultItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Items.GetVaultItems(new GetVaultItemsRequest
    {
        VaultUuid = "some example string",
        Filter = "title eq \"Some Item Name\"",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Item1PasswordConnectItemsApi>
}
catch (ApiException<GetVaultItemsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVaultItemsRequest](src/Password1/Requests/Items/GetVaultItemsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Item1PasswordConnectItemsApi](src/Password1/Models/Item1PasswordConnectItemsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetVaultItemsError](src/Password1/Errors/GetVaultItemsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FullItem&gt; PatchVaultItem(PatchVaultItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies a modified RFC6902 JSON Patch document to an Item or ItemField. This endpoint only supports `add`, `remove` and `replace` operations.

When modifying a specific ItemField, the ItemField's ID in the `path` attribute of the operation object: `/fields/{fieldId}`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Items.PatchVaultItem(new PatchVaultItemRequest
    {
        VaultUuid = "some example string",
        ItemUuid = "some example string",
        Body = [new Patch { Op = Op.Replace, Path = "/", Value = new Dictionary<string, JsonElement>() }],
    });
    // TODO: Handle 'response' of type FullItem
}
catch (ApiException<PatchVaultItemError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchVaultItemRequest](src/Password1/Requests/Items/PatchVaultItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FullItem](src/Password1/Models/FullItem.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PatchVaultItemError](src/Password1/Errors/PatchVaultItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FullItem&gt; UpdateVaultItem(UpdateVaultItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Items.UpdateVaultItem(new UpdateVaultItemRequest
    {
        VaultUuid = "some example string",
        ItemUuid = "some example string",
    });
    // TODO: Handle 'response' of type FullItem
}
catch (ApiException<UpdateVaultItemError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateVaultItemRequest](src/Password1/Requests/Items/UpdateVaultItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FullItem](src/Password1/Models/FullItem.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[UpdateVaultItemError](src/Password1/Errors/UpdateVaultItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FullItem&gt; CreateItem(CreateItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new item in the specified vault. The request body must include a FullItem object containing the information needed to create the item, including the vault reference, category, title, and fields.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Items.CreateItem(new CreateItemRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new FullItem
        {
            Vault = new Vault1PasswordConnectItemsApi { Id = "some example string" },
            Category = Category.Login,
        },
    });
    // TODO: Handle 'response' of type FullItem
}
catch (ApiException<CreateItemError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateItemRequest](src/Password1/Requests/Items/CreateItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FullItem](src/Password1/Models/FullItem.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[CreateItemError](src/Password1/Errors/CreateItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteItem(DeleteItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes an item identified by its UUID from the specified vault. This action cannot be undone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Items.DeleteItem(new DeleteItemRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ItemUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteItemError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteItemRequest](src/Password1/Requests/Items/DeleteItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[DeleteItemError](src/Password1/Errors/DeleteItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FullItem&gt; GetItemById(GetItemByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the full details of an item identified by its UUID within the specified vault. This includes all fields, sections, URLs, and associated metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Items.GetItemById(new GetItemByIdRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ItemUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type FullItem
}
catch (ApiException<GetItemByIdError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetItemByIdRequest](src/Password1/Requests/Items/GetItemByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FullItem](src/Password1/Models/FullItem.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetItemByIdError](src/Password1/Errors/GetItemByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Item1PasswordConnectItemsApi&gt;&gt; ListItems(ListItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of items stored in the specified vault. Results can be filtered by title using the filter query parameter. Each returned item includes basic metadata but not the full item details or field values.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Items.ListItems(new ListItemsRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type IReadOnlyList<Item1PasswordConnectItemsApi>
}
catch (ApiException<ListItemsError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListItemsRequest](src/Password1/Requests/Items/ListItemsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Item1PasswordConnectItemsApi](src/Password1/Models/Item1PasswordConnectItemsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[ListItemsError](src/Password1/Errors/ListItemsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FullItem&gt; PatchItem(PatchItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies an add, remove, or replace operation on an item or the fields of an item using the RFC6902 JSON Patch document standard. This allows partial updates to items without replacing the entire object.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Items.PatchItem(new PatchItemRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ItemUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = [new JsonPatch { Op = OpJsonPatch.Add, Path = "some example string" }],
    });
    // TODO: Handle 'response' of type FullItem
}
catch (ApiException<PatchItemError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchItemRequest](src/Password1/Requests/Items/PatchItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FullItem](src/Password1/Models/FullItem.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PatchItemError](src/Password1/Errors/PatchItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FullItem&gt; ReplaceItem(ReplaceItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces an entire item with new fields and values in the specified vault. The request body must include a complete FullItem object that will replace the existing item.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Items.ReplaceItem(new ReplaceItemRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ItemUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new FullItem
        {
            Vault = new Vault1PasswordConnectItemsApi { Id = "some example string" },
            Category = Category.Login,
        },
    });
    // TODO: Handle 'response' of type FullItem
}
catch (ApiException<ReplaceItemError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReplaceItemRequest](src/Password1/Requests/Items/ReplaceItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FullItem](src/Password1/Models/FullItem.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[ReplaceItemError](src/Password1/Errors/ReplaceItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Metrics

> Source: [Metrics](src/Password1/Api/Metrics.cs)

<details>
<summary><code>Task&lt;string&gt; GetPrometheusMetrics(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

See Prometheus documentation for a complete data model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metrics.GetPrometheusMetrics();
    // TODO: Handle 'response' of type string
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Password1/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## People

> Source: [People](src/Password1/Api/People.cs)

<details>
<summary><code>Task&lt;PersonPage&gt; GetApiPeopleV1(GetApiPeopleV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the people in your organization. Use `filter` and
`q` to narrow the results, and follow the `next` link (also provided in the
`link` response header) to page through large result sets.

**Required scope:** `People.Read` (Read-only access to people and teams)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.GetApiPeopleV1(new GetApiPeopleV1Request());
    // TODO: Handle 'response' of type PersonPage
}
catch (ApiException<GetApiPeopleV1Error> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiPeopleV1Request](src/Password1/Requests/People/GetApiPeopleV1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PersonPage](src/Password1/Models/PersonPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiPeopleV1Error](src/Password1/Errors/GetApiPeopleV1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Person&gt; GetApiPeopleV1ById(GetApiPeopleV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches a single person by their SaaS Manager ID (a UUID) or by email address. If an email
address matches more than one person a 409 Conflict is returned.

**Required scope:** `People.Read` (Read-only access to people and teams)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.GetApiPeopleV1ById(new GetApiPeopleV1ByIdRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Person
}
catch (ApiException<GetApiPeopleV1ByIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiPeopleV1ByIdRequest](src/Password1/Requests/People/GetApiPeopleV1ByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Person](src/Password1/Models/Person.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiPeopleV1ByIdError](src/Password1/Errors/GetApiPeopleV1ByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PersonAppPage&gt; GetApiPeopleV1ByIdApps(GetApiPeopleV1ByIdAppsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the applications a person has an account on, identified by their
SaaS Manager ID or email address. If an email address matches more than one person a 409
Conflict is returned.

**Required scope:** `People.Read` (Read-only access to people and teams)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.GetApiPeopleV1ByIdApps(new GetApiPeopleV1ByIdAppsRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type PersonAppPage
}
catch (ApiException<GetApiPeopleV1ByIdAppsError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiPeopleV1ByIdAppsRequest](src/Password1/Requests/People/GetApiPeopleV1ByIdAppsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PersonAppPage](src/Password1/Models/PersonAppPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiPeopleV1ByIdAppsError](src/Password1/Errors/GetApiPeopleV1ByIdAppsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Person&gt; PatchApiPeopleV1ById(PatchApiPeopleV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially updates a person: only the fields present in the request body are changed.
Omitting a field leaves it untouched, whereas sending an explicit `null` clears it.
At least one field must be supplied.

**Required scope:** `People.Write` (Write access to people and teams)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.PatchApiPeopleV1ById(new PatchApiPeopleV1ByIdRequest
    {
        Id = "some example string",
        Body = new PersonPatch
        {
            JobTitle = "Senior Customer Success Manager",
            CostCenter = "Customer Success",
            LineManagerEmail = "jane.smith@example.com",
        },
    });
    // TODO: Handle 'response' of type Person
}
catch (ApiException<PatchApiPeopleV1ByIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchApiPeopleV1ByIdRequest](src/Password1/Requests/People/PatchApiPeopleV1ByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Person](src/Password1/Models/Person.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PatchApiPeopleV1ByIdError](src/Password1/Errors/PatchApiPeopleV1ByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Person&gt; PutApiPeopleV1ById(PutApiPeopleV1ByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new person, or fully replaces an existing one when an ID is supplied (in the
route or in the body). When creating, the email address must not already be in use.
Set the line manager with lineManagerId or lineManagerEmail. Team membership is replaced
wholesale: supply either teams (by ID or name) or teamIds (not both) — omitting both
removes the person's manually-assigned teams.

**Required scope:** `People.Write` (Write access to people and teams)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.PutApiPeopleV1ById(new PutApiPeopleV1ByIdRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Person
}
catch (ApiException<PutApiPeopleV1ByIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApiPeopleV1ByIdRequest](src/Password1/Requests/People/PutApiPeopleV1ByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Person](src/Password1/Models/Person.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PutApiPeopleV1ByIdError](src/Password1/Errors/PutApiPeopleV1ByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Scim

> Source: [Scim](src/Password1/Api/Scim.cs)

<details>
<summary><code>Task DeleteApiScimV2UsersByUserId(DeleteApiScimV2UsersByUserIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a user's SaaS Manager access, following the SCIM 2.0 protocol (RFC 7644). Returns
204 No Content on success. System-managed and EPM-managed users cannot be deleted (400).

**Required scope:** `Users.Write` (Write access to users with access to SaaS Manager)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Scim.DeleteApiScimV2UsersByUserId(new DeleteApiScimV2UsersByUserIdRequest
    {
        UserId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteApiScimV2UsersByUserIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApiScimV2UsersByUserIdRequest](src/Password1/Requests/Scim/DeleteApiScimV2UsersByUserIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[DeleteApiScimV2UsersByUserIdError](src/Password1/Errors/DeleteApiScimV2UsersByUserIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScimResourceTypeScimListResponse&gt; GetApiScimV2ResourceTypes(GetApiScimV2ResourceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the SCIM 2.0 resource types this provider exposes (RFC 7643), in a SCIM `ListResponse`
envelope. SCIM clients read this during discovery. Per the SCIM standard, supplying a `filter`
is not permitted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scim.GetApiScimV2ResourceTypes(new GetApiScimV2ResourceTypesRequest());
    // TODO: Handle 'response' of type ScimResourceTypeScimListResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiScimV2ResourceTypesRequest](src/Password1/Requests/Scim/GetApiScimV2ResourceTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScimResourceTypeScimListResponse](src/Password1/Models/ScimResourceTypeScimListResponse.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Password1/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScimResourceType&gt; GetApiScimV2ResourceTypesUser(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the SCIM 2.0 "User" resource type definition (RFC 7643).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scim.GetApiScimV2ResourceTypesUser();
    // TODO: Handle 'response' of type ScimResourceType
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScimResourceType](src/Password1/Models/ScimResourceType.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Password1/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScimUserScimListResponse&gt; GetApiScimV2Users(GetApiScimV2UsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists users with SaaS Manager access, following the SCIM 2.0 protocol (RFC 7644). Results
are returned in a SCIM `ListResponse` envelope (`totalResults`, `itemsPerPage`,
`startIndex`, `Resources`).

Paging is SCIM-style — 1-based `startIndex` plus `count` (default and maximum 100) — not
the cursor paging used elsewhere in the SaaS Manager API. An optional SCIM `filter`
expression (e.g. `userName eq "john.doe@example.com"`) narrows the results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scim.GetApiScimV2Users(new GetApiScimV2UsersRequest());
    // TODO: Handle 'response' of type ScimUserScimListResponse
}
catch (ApiException<GetApiScimV2UsersError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiScimV2UsersRequest](src/Password1/Requests/Scim/GetApiScimV2UsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScimUserScimListResponse](src/Password1/Models/ScimUserScimListResponse.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiScimV2UsersError](src/Password1/Errors/GetApiScimV2UsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScimUser&gt; GetApiScimV2UsersByUserId(GetApiScimV2UsersByUserIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches a single user by SCIM resource ID, following the SCIM 2.0 protocol (RFC 7644).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scim.GetApiScimV2UsersByUserId(new GetApiScimV2UsersByUserIdRequest
    {
        UserId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ScimUser
}
catch (ApiException<GetApiScimV2UsersByUserIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiScimV2UsersByUserIdRequest](src/Password1/Requests/Scim/GetApiScimV2UsersByUserIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScimUser](src/Password1/Models/ScimUser.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiScimV2UsersByUserIdError](src/Password1/Errors/GetApiScimV2UsersByUserIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScimUser&gt; PatchApiScimV2UsersByUserId(PatchApiScimV2UsersByUserIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies a SCIM PATCH operation set to a user, following the SCIM 2.0 protocol (RFC 7644).
The request body must use the SCIM PatchOp schema
(`urn:ietf:params:scim:api:messages:2.0:PatchOp`) and supply one or more `add`/`replace`/
`remove` operations, each with a `path`. `userName` is immutable. EPM-managed and
system-managed users cannot be modified (403).

**Required scope:** `Users.Write` (Write access to users with access to SaaS Manager)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scim.PatchApiScimV2UsersByUserId(new PatchApiScimV2UsersByUserIdRequest
    {
        UserId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new ScimPatch
        {
            Schemas = ["urn:ietf:params:scim:api:messages:2.0:PatchOp"],
            Operations = [
                new ScimPatchOp { Op = OpSaaSManagerScimApi.Replace, Path = "title" },
                new ScimPatchOp { Op = OpSaaSManagerScimApi.Replace, Path = "name.givenName" },
                new ScimPatchOp { Op = OpSaaSManagerScimApi.Replace, Path = "active" },
            ],
        },
    });
    // TODO: Handle 'response' of type ScimUser
}
catch (ApiException<PatchApiScimV2UsersByUserIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchApiScimV2UsersByUserIdRequest](src/Password1/Requests/Scim/PatchApiScimV2UsersByUserIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScimUser](src/Password1/Models/ScimUser.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PatchApiScimV2UsersByUserIdError](src/Password1/Errors/PatchApiScimV2UsersByUserIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScimUser&gt; PostApiScimV2Users(PostApiScimV2UsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a user, following the SCIM 2.0 protocol (RFC 7644). `userName` is required and must
belong to a domain verified for your organization; it must not already be in use (a
duplicate returns 409). Server-controlled fields (`id`, `meta`) are ignored on the request
and set by the service. Returns 201 with the created user and a `Location` header.

**Required scope:** `Users.Write` (Write access to users with access to SaaS Manager)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scim.PostApiScimV2Users(new PostApiScimV2UsersRequest { Body = new ScimUser() });
    // TODO: Handle 'response' of type ScimUser
}
catch (ApiException<PostApiScimV2UsersError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostApiScimV2UsersRequest](src/Password1/Requests/Scim/PostApiScimV2UsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScimUser](src/Password1/Models/ScimUser.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PostApiScimV2UsersError](src/Password1/Errors/PostApiScimV2UsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScimUser&gt; PutApiScimV2UsersByUserId(PutApiScimV2UsersByUserIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces a user's attributes, following the SCIM 2.0 protocol (RFC 7644). Server-controlled
fields (`id`, `meta`) are ignored on the request. EPM-managed and system-managed users, and
users shared across multiple organizations, cannot be modified (403).

**Required scope:** `Users.Write` (Write access to users with access to SaaS Manager)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scim.PutApiScimV2UsersByUserId(new PutApiScimV2UsersByUserIdRequest
    {
        UserId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new ScimUser(),
    });
    // TODO: Handle 'response' of type ScimUser
}
catch (ApiException<PutApiScimV2UsersByUserIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApiScimV2UsersByUserIdRequest](src/Password1/Requests/Scim/PutApiScimV2UsersByUserIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScimUser](src/Password1/Models/ScimUser.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PutApiScimV2UsersByUserIdError](src/Password1/Errors/PutApiScimV2UsersByUserIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SignInAttempts

> Source: [SignInAttempts](src/Password1/Api/SignInAttempts.cs)

<details>
<summary><code>Task&lt;SignInAttemptResponse&gt; ListSignInAttemptsV2(ListSignInAttemptsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about sign-in attempts to 1Password accounts. Each record includes the name and IP address of the user who attempted to sign in, when the attempt was made, the type of sign-in, the country, and for failed attempts the cause of failure. The request must include either a cursor from a previous response or a ResetCursor object with a start time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SignInAttempts.ListSignInAttemptsV2(new ListSignInAttemptsV2Request
    {
        Body = new EventRequest(),
    });
    // TODO: Handle 'response' of type SignInAttemptResponse
}
catch (ApiException<ListSignInAttemptsV2Error> ex)
{
    if (ex.Error.TryGetError1PasswordEventsAuditEventsApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordEventsAuditEventsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSignInAttemptsV2Request](src/Password1/Requests/SignInAttempts/ListSignInAttemptsV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SignInAttemptResponse](src/Password1/Models/SignInAttemptResponse.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[ListSignInAttemptsV2Error](src/Password1/Errors/ListSignInAttemptsV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Teams

> Source: [Teams](src/Password1/Api/Teams.cs)

<details>
<summary><code>Task DeleteApiPeopleV1TeamsById(DeleteApiPeopleV1TeamsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the team with the given ID, along with its descendants, and removes the
corresponding memberships from people. Teams that are in use by integrations cannot be
deleted.

**Required scope:** `People.Write` (Write access to people and teams)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Teams.DeleteApiPeopleV1TeamsById(new DeleteApiPeopleV1TeamsByIdRequest { Id = "some example string" });
}
catch (ApiException<DeleteApiPeopleV1TeamsByIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApiPeopleV1TeamsByIdRequest](src/Password1/Requests/Teams/DeleteApiPeopleV1TeamsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[DeleteApiPeopleV1TeamsByIdError](src/Password1/Errors/DeleteApiPeopleV1TeamsByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TeamListItem&gt; GetApiPeopleV1TeamsById(GetApiPeopleV1TeamsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches a single team by ID, including its parent team ID (if any).

**Required scope:** `People.Read` (Read-only access to people and teams)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.GetApiPeopleV1TeamsById(new GetApiPeopleV1TeamsByIdRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type TeamListItem
}
catch (ApiException<GetApiPeopleV1TeamsByIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiPeopleV1TeamsByIdRequest](src/Password1/Requests/Teams/GetApiPeopleV1TeamsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamListItem](src/Password1/Models/TeamListItem.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiPeopleV1TeamsByIdError](src/Password1/Errors/GetApiPeopleV1TeamsByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;TeamListItem&gt;&gt; GetApiPeopleV1TeamsList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all teams as a flat list; each entry carries its parent team ID (if any).

**Required scope:** `People.Read` (Read-only access to people and teams)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.GetApiPeopleV1TeamsList();
    // TODO: Handle 'response' of type IReadOnlyList<TeamListItem>
}
catch (ApiException<GetApiPeopleV1TeamsListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[TeamListItem](src/Password1/Models/TeamListItem.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiPeopleV1TeamsListError](src/Password1/Errors/GetApiPeopleV1TeamsListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;TeamTree&gt;&gt; GetApiPeopleV1TeamsTree(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all teams as a nested tree, starting from the root teams.

**Required scope:** `People.Read` (Read-only access to people and teams)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.GetApiPeopleV1TeamsTree();
    // TODO: Handle 'response' of type IReadOnlyList<TeamTree>
}
catch (ApiException<GetApiPeopleV1TeamsTreeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[TeamTree](src/Password1/Models/TeamTree.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiPeopleV1TeamsTreeError](src/Password1/Errors/GetApiPeopleV1TeamsTreeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TeamListItem&gt; PutApiPeopleV1Teams(PutApiPeopleV1TeamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new team when no ID is supplied (returns 201 with the created team), or updates
an existing team's name and/or parent when an ID is supplied (returns 200). A team cannot
be moved beneath one of its own descendants.

**Required scope:** `People.Write` (Write access to people and teams)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.PutApiPeopleV1Teams(new PutApiPeopleV1TeamsRequest
    {
        Body = new TeamListItem
        {
            ParentId = "65207c3ffa0d2abb07955315",
            Id = "65207c3ffa0d2abb07955316",
            Name = "Customer Success",
        },
    });
    // TODO: Handle 'response' of type TeamListItem
}
catch (ApiException<PutApiPeopleV1TeamsError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApiPeopleV1TeamsRequest](src/Password1/Requests/Teams/PutApiPeopleV1TeamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamListItem](src/Password1/Models/TeamListItem.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PutApiPeopleV1TeamsError](src/Password1/Errors/PutApiPeopleV1TeamsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Vaults

> Source: [Vaults](src/Password1/Api/Vaults.cs)

<details>
<summary><code>Task&lt;Vault1PasswordConnectServerVaultsApi&gt; GetVaultById1(GetVaultById1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Vaults.GetVaultById1(new GetVaultById1Request { VaultUuid = "some example string" });
    // TODO: Handle 'response' of type Vault1PasswordConnectServerVaultsApi
}
catch (ApiException<GetVaultById1Error> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVaultById1Request](src/Password1/Requests/Vaults/GetVaultById1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Vault1PasswordConnectServerVaultsApi](src/Password1/Models/Vault1PasswordConnectServerVaultsApi.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetVaultById1Error](src/Password1/Errors/GetVaultById1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Vault1PasswordConnectServerVaultsApi&gt;&gt; GetVaults(GetVaultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Vaults.GetVaults(new GetVaultsRequest { Filter = "name eq \"Some Vault Name\"" });
    // TODO: Handle 'response' of type IReadOnlyList<Vault1PasswordConnectServerVaultsApi>
}
catch (ApiException<GetVaultsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVaultsRequest](src/Password1/Requests/Vaults/GetVaultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Vault1PasswordConnectServerVaultsApi](src/Password1/Models/Vault1PasswordConnectServerVaultsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetVaultsError](src/Password1/Errors/GetVaultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Vault1PasswordConnectServerVaultsApi&gt; GetVaultById(GetVaultByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about a specific vault identified by its UUID, including its name, description, attribute version, content version, and item count.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Vaults.GetVaultById(new GetVaultByIdRequest
    {
        VaultUuid = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type Vault1PasswordConnectServerVaultsApi
}
catch (ApiException<GetVaultByIdError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVaultByIdRequest](src/Password1/Requests/Vaults/GetVaultByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Vault1PasswordConnectServerVaultsApi](src/Password1/Models/Vault1PasswordConnectServerVaultsApi.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetVaultByIdError](src/Password1/Errors/GetVaultByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Vault1PasswordConnectServerVaultsApi&gt;&gt; ListVaults(ListVaultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all vaults the Connect server has been authorized to access. Each vault includes its unique identifier, name, description, and attribute version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Vaults.ListVaults(new ListVaultsRequest());
    // TODO: Handle 'response' of type IReadOnlyList<Vault1PasswordConnectServerVaultsApi>
}
catch (ApiException<ListVaultsError> ex)
{
    if (ex.Error.TryGetError1PasswordConnectActivityApi(out var error))
    {
        // TODO: Handle 'error' of type Error1PasswordConnectActivityApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVaultsRequest](src/Password1/Requests/Vaults/ListVaultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Vault1PasswordConnectServerVaultsApi](src/Password1/Models/Vault1PasswordConnectServerVaultsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[ListVaultsError](src/Password1/Errors/ListVaultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Workflows

> Source: [Workflows](src/Password1/Api/Workflows.cs)

<details>
<summary><code>Task&lt;WorkflowPage&gt; GetApiWorkflowsV1(GetApiWorkflowsV1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the published workflows in your organization, including each
workflow's trigger and steps. Use `filter` and `q` to narrow the results, and
follow the `next` link (also provided in the `link` response header) to page
through large result sets.

**Required scope:** `Workflows.Read` (Read-only access to workflow definitions)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflows.GetApiWorkflowsV1(new GetApiWorkflowsV1Request());
    // TODO: Handle 'response' of type WorkflowPage
}
catch (ApiException<GetApiWorkflowsV1Error> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiWorkflowsV1Request](src/Password1/Requests/Workflows/GetApiWorkflowsV1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WorkflowPage](src/Password1/Models/WorkflowPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiWorkflowsV1Error](src/Password1/Errors/GetApiWorkflowsV1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WorkflowPage&gt; GetApiWorkflowsV1ByWorkflowId(GetApiWorkflowsV1ByWorkflowIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the published workflow with the given ID, including its trigger and steps. The
workflow is returned inside a one-item result page (empty if no workflow has that ID).

**Required scope:** `Workflows.Read` (Read-only access to workflow definitions)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflows.GetApiWorkflowsV1ByWorkflowId(new GetApiWorkflowsV1ByWorkflowIdRequest
    {
        WorkflowId = "some example string",
    });
    // TODO: Handle 'response' of type WorkflowPage
}
catch (ApiException<GetApiWorkflowsV1ByWorkflowIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiWorkflowsV1ByWorkflowIdRequest](src/Password1/Requests/Workflows/GetApiWorkflowsV1ByWorkflowIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WorkflowPage](src/Password1/Models/WorkflowPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiWorkflowsV1ByWorkflowIdError](src/Password1/Errors/GetApiWorkflowsV1ByWorkflowIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WorkflowRunPage&gt; GetApiWorkflowsV1ByWorkflowIdRuns(GetApiWorkflowsV1ByWorkflowIdRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the runs (individual executions) of a workflow, including the
run's context, current step states and any waiting actions. Use `filter` and
`q` to narrow the results, and follow the `next` link to page through large
result sets.

**Variables:** workflow variable values are not returned by default. Pass the
`variables` query parameter — a comma-separated list of variable IDs — to include
those variables' values in each run's context. Reading the value of a **secret** (password)
variable additionally requires the `Workflows.Runs.ReadSecrets` scope; requesting a
secret variable without it returns `401`.

**Required scope:** `Workflows.Runs.Read` (Read-only access to workflow runs)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflows.GetApiWorkflowsV1ByWorkflowIdRuns(new GetApiWorkflowsV1ByWorkflowIdRunsRequest
    {
        WorkflowId = "some example string",
    });
    // TODO: Handle 'response' of type WorkflowRunPage
}
catch (ApiException<GetApiWorkflowsV1ByWorkflowIdRunsError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiWorkflowsV1ByWorkflowIdRunsRequest](src/Password1/Requests/Workflows/GetApiWorkflowsV1ByWorkflowIdRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WorkflowRunPage](src/Password1/Models/WorkflowRunPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiWorkflowsV1ByWorkflowIdRunsError](src/Password1/Errors/GetApiWorkflowsV1ByWorkflowIdRunsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WorkflowRunPage&gt; GetApiWorkflowsV1ByWorkflowIdRunsByRunId(GetApiWorkflowsV1ByWorkflowIdRunsByRunIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the run with the given ID for the workflow, including its context and step states,
inside a one-item result page (empty if no run has that ID). The `variables` query
parameter and the `Workflows.Runs.ReadSecrets` scope behave as for listing runs.

**Required scope:** `Workflows.Runs.Read` (Read-only access to workflow runs)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflows.GetApiWorkflowsV1ByWorkflowIdRunsByRunId(
        new GetApiWorkflowsV1ByWorkflowIdRunsByRunIdRequest
        {
            WorkflowId = "some example string",
            RunId = "some example string",
        });
    // TODO: Handle 'response' of type WorkflowRunPage
}
catch (ApiException<GetApiWorkflowsV1ByWorkflowIdRunsByRunIdError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiWorkflowsV1ByWorkflowIdRunsByRunIdRequest](src/Password1/Requests/Workflows/GetApiWorkflowsV1ByWorkflowIdRunsByRunIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WorkflowRunPage](src/Password1/Models/WorkflowRunPage.cs)</code>

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[GetApiWorkflowsV1ByWorkflowIdRunsByRunIdError](src/Password1/Errors/GetApiWorkflowsV1ByWorkflowIdRunsByRunIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalName(PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires a named signal (for example an approval or rejection) on a workflow step that is
currently waiting for input, allowing the run to continue. The valid signals for a waiting
step — and the URL to call to fire each one — are listed under the step's `waiting.actions`
in the run's response, so a client can simply `POST` to the supplied `href`.

Returns `200` when the signal was fired and the run advanced. Returns `409` if the
step is no longer waiting (for example it has already been signalled or has timed out), and
`404` if the run or workflow cannot be found.

**Required scope:** `Workflows.Runs.Execute` (Execute workflow run actions)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Workflows.PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalName(
        new PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameRequest
        {
            WorkflowId = "some example string",
            RunId = "some example string",
            ActivityId = "some example string",
            SignalName = "some example string",
        });
}
catch (ApiException<PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError> ex)
{
    if (ex.Error.TryGetErrorSaaSManagerApplicationsApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorSaaSManagerApplicationsApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameRequest](src/Password1/Requests/Workflows/PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Password1/Core/Exceptions/ApiException.cs)&lt;[PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError](src/Password1/Errors/PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

