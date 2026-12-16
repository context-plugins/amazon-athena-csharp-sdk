# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonAthenaClient](src/AmazonAthena/AmazonAthenaClient.cs)

## CalculationExecution

> Source: [CalculationExecution](src/AmazonAthena/Api/CalculationExecution.cs)

<details>
<summary><code>Task GetCalculationExecution(GetCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a previously submitted calculation execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CalculationExecution.GetCalculationExecution(new GetCalculationExecutionOperationRequest
    {
        XAmzTarget = XAmzTarget.AmazonAthenaGetCalculationExecution,
    });
}
catch (ApiException<GetCalculationExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CalculationExecution.GetCalculationExecutionAsResult(
    new GetCalculationExecutionOperationRequest { XAmzTarget = XAmzTarget.AmazonAthenaGetCalculationExecution });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCalculationExecutionOperationRequest](src/AmazonAthena/Requests/CalculationExecution/GetCalculationExecutionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetCalculationExecutionError](src/AmazonAthena/Errors/GetCalculationExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCalculationExecutionError&gt;&gt; GetCalculationExecutionAsResult(GetCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCalculationExecutions(ListCalculationExecutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the calculations that have been submitted to a session in descending order. Newer calculations are listed first; older calculations are listed later.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CalculationExecution.ListCalculationExecutions(new ListCalculationExecutionsOperationRequest
    {
        XAmzTarget = XAmzTargetListCalculationExecutions.AmazonAthenaListCalculationExecutions,
    });
}
catch (ApiException<ListCalculationExecutionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CalculationExecution.ListCalculationExecutionsAsResult(
    new ListCalculationExecutionsOperationRequest
    {
        XAmzTarget = XAmzTargetListCalculationExecutions.AmazonAthenaListCalculationExecutions,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCalculationExecutionsOperationRequest](src/AmazonAthena/Requests/CalculationExecution/ListCalculationExecutionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListCalculationExecutionsError](src/AmazonAthena/Errors/ListCalculationExecutionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListCalculationExecutionsError&gt;&gt; ListCalculationExecutionsAsResult(ListCalculationExecutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartCalculationExecution(StartCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits calculations for execution within a session. You can supply the code to run as an inline code block within the request. The request syntax requires the StartCalculationExecutionRequest$CodeBlock parameter or the CalculationConfiguration$CodeBlock parameter, but not both. Because CalculationConfiguration$CodeBlock is deprecated, use the StartCalculationExecutionRequest$CodeBlock parameter instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CalculationExecution.StartCalculationExecution(new StartCalculationExecutionOperationRequest
    {
        XAmzTarget = XAmzTargetStartCalculationExecution.AmazonAthenaStartCalculationExecution,
    });
}
catch (ApiException<StartCalculationExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CalculationExecution.StartCalculationExecutionAsResult(
    new StartCalculationExecutionOperationRequest
    {
        XAmzTarget = XAmzTargetStartCalculationExecution.AmazonAthenaStartCalculationExecution,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartCalculationExecutionOperationRequest](src/AmazonAthena/Requests/CalculationExecution/StartCalculationExecutionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[StartCalculationExecutionError](src/AmazonAthena/Errors/StartCalculationExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartCalculationExecutionError&gt;&gt; StartCalculationExecutionAsResult(StartCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopCalculationExecution(StopCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Requests the cancellation of a calculation. A StopCalculationExecution call on a calculation that is already in a terminal state (for example, STOPPED, FAILED, or COMPLETED) succeeds but has no effect. Cancelling a calculation is done on a best effort basis. If a calculation cannot be cancelled, you can be charged for its completion. If you are concerned about being charged for a calculation that cannot be cancelled, consider terminating the session in which the calculation is running.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CalculationExecution.StopCalculationExecution(new StopCalculationExecutionOperationRequest
    {
        XAmzTarget = XAmzTargetStopCalculationExecution.AmazonAthenaStopCalculationExecution,
    });
}
catch (ApiException<StopCalculationExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CalculationExecution.StopCalculationExecutionAsResult(
    new StopCalculationExecutionOperationRequest
    {
        XAmzTarget = XAmzTargetStopCalculationExecution.AmazonAthenaStopCalculationExecution,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopCalculationExecutionOperationRequest](src/AmazonAthena/Requests/CalculationExecution/StopCalculationExecutionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[StopCalculationExecutionError](src/AmazonAthena/Errors/StopCalculationExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopCalculationExecutionError&gt;&gt; StopCalculationExecutionAsResult(StopCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CapacityReservationApi

> Source: [CapacityReservationApi](src/AmazonAthena/Api/CapacityReservationApi.cs)

<details>
<summary><code>Task CancelCapacityReservation(CancelCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the capacity reservation with the specified name. Cancelled reservations remain in your account and will be deleted 45 days after cancellation. During the 45 days, you cannot re-purpose or reuse a reservation that has been cancelled, but you can refer to its tags and view it for historical reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CapacityReservationApi.CancelCapacityReservation(new CancelCapacityReservationRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaCapacityReservationApi.AmazonAthenaCancelCapacityReservation,
    });
}
catch (ApiException<CancelCapacityReservationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CapacityReservationApi.CancelCapacityReservationAsResult(new CancelCapacityReservationRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaCapacityReservationApi.AmazonAthenaCancelCapacityReservation,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelCapacityReservationRequest](src/AmazonAthena/Requests/CapacityReservationApi/CancelCapacityReservationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[CancelCapacityReservationError](src/AmazonAthena/Errors/CancelCapacityReservationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CancelCapacityReservationError&gt;&gt; CancelCapacityReservationAsResult(CancelCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateCapacityReservation(CreateCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a capacity reservation with the specified name and number of requested data processing units.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CapacityReservationApi.CreateCapacityReservation(new CreateCapacityReservationRequest
    {
        XAmzTarget = XAmzTargetCreateCapacityReservation.AmazonAthenaCreateCapacityReservation,
    });
}
catch (ApiException<CreateCapacityReservationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CapacityReservationApi.CreateCapacityReservationAsResult(new CreateCapacityReservationRequest
{
    XAmzTarget = XAmzTargetCreateCapacityReservation.AmazonAthenaCreateCapacityReservation,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCapacityReservationRequest](src/AmazonAthena/Requests/CapacityReservationApi/CreateCapacityReservationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[CreateCapacityReservationError](src/AmazonAthena/Errors/CreateCapacityReservationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateCapacityReservationError&gt;&gt; CreateCapacityReservationAsResult(CreateCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCapacityReservation(DeleteCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a cancelled capacity reservation. A reservation must be cancelled before it can be deleted. A deleted reservation is immediately removed from your account and can no longer be referenced, including by its ARN. A deleted reservation cannot be called by GetCapacityReservation, and deleted reservations do not appear in the output of ListCapacityReservations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CapacityReservationApi.DeleteCapacityReservation(new DeleteCapacityReservationRequest
    {
        XAmzTarget = XAmzTargetDeleteCapacityReservation.AmazonAthenaDeleteCapacityReservation,
    });
}
catch (ApiException<DeleteCapacityReservationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CapacityReservationApi.DeleteCapacityReservationAsResult(new DeleteCapacityReservationRequest
{
    XAmzTarget = XAmzTargetDeleteCapacityReservation.AmazonAthenaDeleteCapacityReservation,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCapacityReservationRequest](src/AmazonAthena/Requests/CapacityReservationApi/DeleteCapacityReservationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[DeleteCapacityReservationError](src/AmazonAthena/Errors/DeleteCapacityReservationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteCapacityReservationError&gt;&gt; DeleteCapacityReservationAsResult(DeleteCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCapacityReservation(GetCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the capacity reservation with the specified name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CapacityReservationApi.GetCapacityReservation(new GetCapacityReservationRequest
    {
        XAmzTarget = XAmzTargetGetCapacityReservation.AmazonAthenaGetCapacityReservation,
    });
}
catch (ApiException<GetCapacityReservationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CapacityReservationApi.GetCapacityReservationAsResult(new GetCapacityReservationRequest
{
    XAmzTarget = XAmzTargetGetCapacityReservation.AmazonAthenaGetCapacityReservation,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCapacityReservationRequest](src/AmazonAthena/Requests/CapacityReservationApi/GetCapacityReservationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetCapacityReservationError](src/AmazonAthena/Errors/GetCapacityReservationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCapacityReservationError&gt;&gt; GetCapacityReservationAsResult(GetCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCapacityReservations(ListCapacityReservationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the capacity reservations for the current account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CapacityReservationApi.ListCapacityReservations(new ListCapacityReservationsRequest
    {
        XAmzTarget = XAmzTargetListCapacityReservations.AmazonAthenaListCapacityReservations,
    });
}
catch (ApiException<ListCapacityReservationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CapacityReservationApi.ListCapacityReservationsAsResult(new ListCapacityReservationsRequest
{
    XAmzTarget = XAmzTargetListCapacityReservations.AmazonAthenaListCapacityReservations,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCapacityReservationsRequest](src/AmazonAthena/Requests/CapacityReservationApi/ListCapacityReservationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListCapacityReservationsError](src/AmazonAthena/Errors/ListCapacityReservationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListCapacityReservationsError&gt;&gt; ListCapacityReservationsAsResult(ListCapacityReservationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCapacityReservation(UpdateCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the number of requested data processing units for the capacity reservation with the specified name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CapacityReservationApi.UpdateCapacityReservation(new UpdateCapacityReservationRequest
    {
        XAmzTarget = XAmzTargetUpdateCapacityReservation.AmazonAthenaUpdateCapacityReservation,
    });
}
catch (ApiException<UpdateCapacityReservationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CapacityReservationApi.UpdateCapacityReservationAsResult(new UpdateCapacityReservationRequest
{
    XAmzTarget = XAmzTargetUpdateCapacityReservation.AmazonAthenaUpdateCapacityReservation,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCapacityReservationRequest](src/AmazonAthena/Requests/CapacityReservationApi/UpdateCapacityReservationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[UpdateCapacityReservationError](src/AmazonAthena/Errors/UpdateCapacityReservationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateCapacityReservationError&gt;&gt; UpdateCapacityReservationAsResult(UpdateCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataCatalogs

> Source: [DataCatalogs](src/AmazonAthena/Api/DataCatalogs.cs)

<details>
<summary><code>Task CreateDataCatalog(CreateDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates (registers) a data catalog with the specified name and properties. Catalogs created are visible to all users of the same Amazon Web Services account. For a FEDERATED catalog, this API operation creates the following resources. CFN Stack Name with a maximum length of 128 characters and prefix athenafederatedcatalog-CATALOG_NAME_SANITIZED with length 23 characters. Lambda Function Name with a maximum length of 64 characters and prefix athenafederatedcatalog_CATALOG_NAME_SANITIZED with length 23 characters. Glue Connection Name with a maximum length of 255 characters and a prefix athenafederatedcatalog_CATALOG_NAME_SANITIZED with length 23 characters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataCatalogs.CreateDataCatalog(new CreateDataCatalogRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaDataCatalogsApi.AmazonAthenaCreateDataCatalog,
    });
}
catch (ApiException<CreateDataCatalogError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataCatalogs.CreateDataCatalogAsResult(new CreateDataCatalogRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaDataCatalogsApi.AmazonAthenaCreateDataCatalog,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataCatalogRequest](src/AmazonAthena/Requests/DataCatalogs/CreateDataCatalogRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[CreateDataCatalogError](src/AmazonAthena/Errors/CreateDataCatalogError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDataCatalogError&gt;&gt; CreateDataCatalogAsResult(CreateDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDataCatalog(DeleteDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a data catalog.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataCatalogs.DeleteDataCatalog(new DeleteDataCatalogRequest
    {
        XAmzTarget = XAmzTargetDeleteDataCatalog.AmazonAthenaDeleteDataCatalog,
    });
}
catch (ApiException<DeleteDataCatalogError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataCatalogs.DeleteDataCatalogAsResult(new DeleteDataCatalogRequest
{
    XAmzTarget = XAmzTargetDeleteDataCatalog.AmazonAthenaDeleteDataCatalog,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataCatalogRequest](src/AmazonAthena/Requests/DataCatalogs/DeleteDataCatalogRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[DeleteDataCatalogError](src/AmazonAthena/Errors/DeleteDataCatalogError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDataCatalogError&gt;&gt; DeleteDataCatalogAsResult(DeleteDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDataCatalog(GetDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the specified data catalog.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataCatalogs.GetDataCatalog(new GetDataCatalogRequest
    {
        XAmzTarget = XAmzTargetGetDataCatalog.AmazonAthenaGetDataCatalog,
    });
}
catch (ApiException<GetDataCatalogError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataCatalogs.GetDataCatalogAsResult(new GetDataCatalogRequest
{
    XAmzTarget = XAmzTargetGetDataCatalog.AmazonAthenaGetDataCatalog,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataCatalogRequest](src/AmazonAthena/Requests/DataCatalogs/GetDataCatalogRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetDataCatalogError](src/AmazonAthena/Errors/GetDataCatalogError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDataCatalogError&gt;&gt; GetDataCatalogAsResult(GetDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDataCatalogs(ListDataCatalogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the data catalogs in the current Amazon Web Services account. In the Athena console, data catalogs are listed as "data sources" on the Data sources page under the Data source name column.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataCatalogs.ListDataCatalogs(new ListDataCatalogsRequest
    {
        XAmzTarget = XAmzTargetListDataCatalogs.AmazonAthenaListDataCatalogs,
    });
}
catch (ApiException<ListDataCatalogsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataCatalogs.ListDataCatalogsAsResult(new ListDataCatalogsRequest
{
    XAmzTarget = XAmzTargetListDataCatalogs.AmazonAthenaListDataCatalogs,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataCatalogsRequest](src/AmazonAthena/Requests/DataCatalogs/ListDataCatalogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListDataCatalogsError](src/AmazonAthena/Errors/ListDataCatalogsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDataCatalogsError&gt;&gt; ListDataCatalogsAsResult(ListDataCatalogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDataCatalog(UpdateDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the data catalog that has the specified name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataCatalogs.UpdateDataCatalog(new UpdateDataCatalogRequest
    {
        XAmzTarget = XAmzTargetUpdateDataCatalog.AmazonAthenaUpdateDataCatalog,
    });
}
catch (ApiException<UpdateDataCatalogError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataCatalogs.UpdateDataCatalogAsResult(new UpdateDataCatalogRequest
{
    XAmzTarget = XAmzTargetUpdateDataCatalog.AmazonAthenaUpdateDataCatalog,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDataCatalogRequest](src/AmazonAthena/Requests/DataCatalogs/UpdateDataCatalogRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[UpdateDataCatalogError](src/AmazonAthena/Errors/UpdateDataCatalogError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateDataCatalogError&gt;&gt; UpdateDataCatalogAsResult(UpdateDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Databases

> Source: [Databases](src/AmazonAthena/Api/Databases.cs)

<details>
<summary><code>Task GetDatabase(GetDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a database object for the specified database and data catalog.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Databases.GetDatabase(new GetDatabaseRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaDatabasesApi.AmazonAthenaGetDatabase,
    });
}
catch (ApiException<GetDatabaseError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Databases.GetDatabaseAsResult(new GetDatabaseRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaDatabasesApi.AmazonAthenaGetDatabase,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDatabaseRequest](src/AmazonAthena/Requests/Databases/GetDatabaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetDatabaseError](src/AmazonAthena/Errors/GetDatabaseError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDatabaseError&gt;&gt; GetDatabaseAsResult(GetDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDatabases(ListDatabasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the databases in the specified data catalog.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Databases.ListDatabases(new ListDatabasesRequest
    {
        XAmzTarget = XAmzTargetListDatabases.AmazonAthenaListDatabases,
    });
}
catch (ApiException<ListDatabasesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Databases.ListDatabasesAsResult(new ListDatabasesRequest
{
    XAmzTarget = XAmzTargetListDatabases.AmazonAthenaListDatabases,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatabasesRequest](src/AmazonAthena/Requests/Databases/ListDatabasesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListDatabasesError](src/AmazonAthena/Errors/ListDatabasesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDatabasesError&gt;&gt; ListDatabasesAsResult(ListDatabasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## NamedQueries

> Source: [NamedQueries](src/AmazonAthena/Api/NamedQueries.cs)

<details>
<summary><code>Task BatchGetNamedQuery(BatchGetNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of a single named query or a list of up to 50 queries, which you provide as an array of query ID strings. Requires you to have access to the workgroup in which the queries were saved. Use ListNamedQueriesInput to get the list of named query IDs in the specified workgroup. If information could not be retrieved for a submitted query ID, information about the query ID submitted is listed under UnprocessedNamedQueryId. Named queries differ from executed queries. Use BatchGetQueryExecutionInput to get details about each unique query execution, and ListQueryExecutionsInput to get a list of query execution IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NamedQueries.BatchGetNamedQuery(new BatchGetNamedQueryRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaNamedQueriesApi.AmazonAthenaBatchGetNamedQuery,
    });
}
catch (ApiException<BatchGetNamedQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NamedQueries.BatchGetNamedQueryAsResult(new BatchGetNamedQueryRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaNamedQueriesApi.AmazonAthenaBatchGetNamedQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetNamedQueryRequest](src/AmazonAthena/Requests/NamedQueries/BatchGetNamedQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[BatchGetNamedQueryError](src/AmazonAthena/Errors/BatchGetNamedQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetNamedQueryError&gt;&gt; BatchGetNamedQueryAsResult(BatchGetNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateNamedQuery(CreateNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a named query in the specified workgroup. Requires that you have access to the workgroup.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NamedQueries.CreateNamedQuery(new CreateNamedQueryRequest
    {
        XAmzTarget = XAmzTargetCreateNamedQuery.AmazonAthenaCreateNamedQuery,
    });
}
catch (ApiException<CreateNamedQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NamedQueries.CreateNamedQueryAsResult(new CreateNamedQueryRequest
{
    XAmzTarget = XAmzTargetCreateNamedQuery.AmazonAthenaCreateNamedQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNamedQueryRequest](src/AmazonAthena/Requests/NamedQueries/CreateNamedQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[CreateNamedQueryError](src/AmazonAthena/Errors/CreateNamedQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateNamedQueryError&gt;&gt; CreateNamedQueryAsResult(CreateNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteNamedQuery(DeleteNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the named query if you have access to the workgroup in which the query was saved.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NamedQueries.DeleteNamedQuery(new DeleteNamedQueryRequest
    {
        XAmzTarget = XAmzTargetDeleteNamedQuery.AmazonAthenaDeleteNamedQuery,
    });
}
catch (ApiException<DeleteNamedQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NamedQueries.DeleteNamedQueryAsResult(new DeleteNamedQueryRequest
{
    XAmzTarget = XAmzTargetDeleteNamedQuery.AmazonAthenaDeleteNamedQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNamedQueryRequest](src/AmazonAthena/Requests/NamedQueries/DeleteNamedQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[DeleteNamedQueryError](src/AmazonAthena/Errors/DeleteNamedQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteNamedQueryError&gt;&gt; DeleteNamedQueryAsResult(DeleteNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetNamedQuery(GetNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a single query. Requires that you have access to the workgroup in which the query was saved.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NamedQueries.GetNamedQuery(new GetNamedQueryRequest
    {
        XAmzTarget = XAmzTargetGetNamedQuery.AmazonAthenaGetNamedQuery,
    });
}
catch (ApiException<GetNamedQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NamedQueries.GetNamedQueryAsResult(new GetNamedQueryRequest
{
    XAmzTarget = XAmzTargetGetNamedQuery.AmazonAthenaGetNamedQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNamedQueryRequest](src/AmazonAthena/Requests/NamedQueries/GetNamedQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetNamedQueryError](src/AmazonAthena/Errors/GetNamedQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetNamedQueryError&gt;&gt; GetNamedQueryAsResult(GetNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListNamedQueries(ListNamedQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a list of available query IDs only for queries saved in the specified workgroup. Requires that you have access to the specified workgroup. If a workgroup is not specified, lists the saved queries for the primary workgroup.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NamedQueries.ListNamedQueries(new ListNamedQueriesRequest
    {
        XAmzTarget = XAmzTargetListNamedQueries.AmazonAthenaListNamedQueries,
    });
}
catch (ApiException<ListNamedQueriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NamedQueries.ListNamedQueriesAsResult(new ListNamedQueriesRequest
{
    XAmzTarget = XAmzTargetListNamedQueries.AmazonAthenaListNamedQueries,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNamedQueriesRequest](src/AmazonAthena/Requests/NamedQueries/ListNamedQueriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListNamedQueriesError](src/AmazonAthena/Errors/ListNamedQueriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListNamedQueriesError&gt;&gt; ListNamedQueriesAsResult(ListNamedQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateNamedQuery(UpdateNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a NamedQuery object. The database or workgroup cannot be updated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NamedQueries.UpdateNamedQuery(new UpdateNamedQueryRequest
    {
        XAmzTarget = XAmzTargetUpdateNamedQuery.AmazonAthenaUpdateNamedQuery,
    });
}
catch (ApiException<UpdateNamedQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NamedQueries.UpdateNamedQueryAsResult(new UpdateNamedQueryRequest
{
    XAmzTarget = XAmzTargetUpdateNamedQuery.AmazonAthenaUpdateNamedQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNamedQueryRequest](src/AmazonAthena/Requests/NamedQueries/UpdateNamedQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[UpdateNamedQueryError](src/AmazonAthena/Errors/UpdateNamedQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateNamedQueryError&gt;&gt; UpdateNamedQueryAsResult(UpdateNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Notebook

> Source: [Notebook](src/AmazonAthena/Api/Notebook.cs)

<details>
<summary><code>Task CreateNotebook(CreateNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an empty ipynb file in the specified Apache Spark enabled workgroup. Throws an error if a file in the workgroup with the same name already exists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Notebook.CreateNotebook(new CreateNotebookRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaNotebookApi.AmazonAthenaCreateNotebook,
    });
}
catch (ApiException<CreateNotebookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Notebook.CreateNotebookAsResult(new CreateNotebookRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaNotebookApi.AmazonAthenaCreateNotebook,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNotebookRequest](src/AmazonAthena/Requests/Notebook/CreateNotebookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[CreateNotebookError](src/AmazonAthena/Errors/CreateNotebookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateNotebookError&gt;&gt; CreateNotebookAsResult(CreateNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteNotebook(DeleteNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified notebook.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Notebook.DeleteNotebook(new DeleteNotebookRequest
    {
        XAmzTarget = XAmzTargetDeleteNotebook.AmazonAthenaDeleteNotebook,
    });
}
catch (ApiException<DeleteNotebookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Notebook.DeleteNotebookAsResult(new DeleteNotebookRequest
{
    XAmzTarget = XAmzTargetDeleteNotebook.AmazonAthenaDeleteNotebook,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNotebookRequest](src/AmazonAthena/Requests/Notebook/DeleteNotebookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[DeleteNotebookError](src/AmazonAthena/Errors/DeleteNotebookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteNotebookError&gt;&gt; DeleteNotebookAsResult(DeleteNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportNotebook(ExportNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exports the specified notebook and its metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Notebook.ExportNotebook(new ExportNotebookRequest
    {
        XAmzTarget = XAmzTargetExportNotebook.AmazonAthenaExportNotebook,
    });
}
catch (ApiException<ExportNotebookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Notebook.ExportNotebookAsResult(new ExportNotebookRequest
{
    XAmzTarget = XAmzTargetExportNotebook.AmazonAthenaExportNotebook,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportNotebookRequest](src/AmazonAthena/Requests/Notebook/ExportNotebookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ExportNotebookError](src/AmazonAthena/Errors/ExportNotebookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ExportNotebookError&gt;&gt; ExportNotebookAsResult(ExportNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ImportNotebook(ImportNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Imports a single ipynb file to a Spark enabled workgroup. To import the notebook, the request must specify a value for either Payload or NoteBookS3LocationUri. If neither is specified or both are specified, an InvalidRequestException occurs. The maximum file size that can be imported is 10 megabytes. If an ipynb file with the same name already exists in the workgroup, throws an error.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Notebook.ImportNotebook(new ImportNotebookRequest
    {
        XAmzTarget = XAmzTargetImportNotebook.AmazonAthenaImportNotebook,
    });
}
catch (ApiException<ImportNotebookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Notebook.ImportNotebookAsResult(new ImportNotebookRequest
{
    XAmzTarget = XAmzTargetImportNotebook.AmazonAthenaImportNotebook,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportNotebookRequest](src/AmazonAthena/Requests/Notebook/ImportNotebookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ImportNotebookError](src/AmazonAthena/Errors/ImportNotebookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ImportNotebookError&gt;&gt; ImportNotebookAsResult(ImportNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateNotebook(UpdateNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the contents of a Spark notebook.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Notebook.UpdateNotebook(new UpdateNotebookRequest
    {
        XAmzTarget = XAmzTargetUpdateNotebook.AmazonAthenaUpdateNotebook,
    });
}
catch (ApiException<UpdateNotebookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Notebook.UpdateNotebookAsResult(new UpdateNotebookRequest
{
    XAmzTarget = XAmzTargetUpdateNotebook.AmazonAthenaUpdateNotebook,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNotebookRequest](src/AmazonAthena/Requests/Notebook/UpdateNotebookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[UpdateNotebookError](src/AmazonAthena/Errors/UpdateNotebookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateNotebookError&gt;&gt; UpdateNotebookAsResult(UpdateNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## NotebookMetadataApi

> Source: [NotebookMetadataApi](src/AmazonAthena/Api/NotebookMetadataApi.cs)

<details>
<summary><code>Task GetNotebookMetadata(GetNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves notebook metadata for the specified notebook ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotebookMetadataApi.GetNotebookMetadata(new GetNotebookMetadataRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaNotebookMetadataApi.AmazonAthenaGetNotebookMetadata,
    });
}
catch (ApiException<GetNotebookMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotebookMetadataApi.GetNotebookMetadataAsResult(new GetNotebookMetadataRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaNotebookMetadataApi.AmazonAthenaGetNotebookMetadata,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNotebookMetadataRequest](src/AmazonAthena/Requests/NotebookMetadataApi/GetNotebookMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetNotebookMetadataError](src/AmazonAthena/Errors/GetNotebookMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetNotebookMetadataError&gt;&gt; GetNotebookMetadataAsResult(GetNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListNotebookMetadata(ListNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the notebook files for the specified workgroup in paginated format.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotebookMetadataApi.ListNotebookMetadata(new ListNotebookMetadataRequest
    {
        XAmzTarget = XAmzTargetListNotebookMetadata.AmazonAthenaListNotebookMetadata,
    });
}
catch (ApiException<ListNotebookMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotebookMetadataApi.ListNotebookMetadataAsResult(new ListNotebookMetadataRequest
{
    XAmzTarget = XAmzTargetListNotebookMetadata.AmazonAthenaListNotebookMetadata,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNotebookMetadataRequest](src/AmazonAthena/Requests/NotebookMetadataApi/ListNotebookMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListNotebookMetadataError](src/AmazonAthena/Errors/ListNotebookMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListNotebookMetadataError&gt;&gt; ListNotebookMetadataAsResult(ListNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateNotebookMetadata(UpdateNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the metadata for a notebook.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotebookMetadataApi.UpdateNotebookMetadata(new UpdateNotebookMetadataRequest
    {
        XAmzTarget = XAmzTargetUpdateNotebookMetadata.AmazonAthenaUpdateNotebookMetadata,
    });
}
catch (ApiException<UpdateNotebookMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotebookMetadataApi.UpdateNotebookMetadataAsResult(new UpdateNotebookMetadataRequest
{
    XAmzTarget = XAmzTargetUpdateNotebookMetadata.AmazonAthenaUpdateNotebookMetadata,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNotebookMetadataRequest](src/AmazonAthena/Requests/NotebookMetadataApi/UpdateNotebookMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[UpdateNotebookMetadataError](src/AmazonAthena/Errors/UpdateNotebookMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateNotebookMetadataError&gt;&gt; UpdateNotebookMetadataAsResult(UpdateNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonAthena/Api/Operations.cs)

<details>
<summary><code>Task CreatePresignedNotebookUrl(CreatePresignedNotebookUrlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an authentication token and the URL at which the notebook can be accessed. During programmatic access, CreatePresignedNotebookUrl must be called every 10 minutes to refresh the authentication token. For information about granting programmatic access, see Grant programmatic access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreatePresignedNotebookUrl(new CreatePresignedNotebookUrlOperationRequest
    {
        XAmzTarget = XAmzTargetCreatePresignedNotebookUrl.AmazonAthenaCreatePresignedNotebookUrl,
    });
}
catch (ApiException<CreatePresignedNotebookUrlError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreatePresignedNotebookUrlAsResult(new CreatePresignedNotebookUrlOperationRequest
{
    XAmzTarget = XAmzTargetCreatePresignedNotebookUrl.AmazonAthenaCreatePresignedNotebookUrl,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePresignedNotebookUrlOperationRequest](src/AmazonAthena/Requests/Operations/CreatePresignedNotebookUrlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[CreatePresignedNotebookUrlError](src/AmazonAthena/Errors/CreatePresignedNotebookUrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePresignedNotebookUrlError&gt;&gt; CreatePresignedNotebookUrlAsResult(CreatePresignedNotebookUrlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCalculationExecutionCode(GetCalculationExecutionCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the unencrypted code that was executed for the calculation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetCalculationExecutionCode(new GetCalculationExecutionCodeOperationRequest
    {
        XAmzTarget = XAmzTargetGetCalculationExecutionCode.AmazonAthenaGetCalculationExecutionCode,
    });
}
catch (ApiException<GetCalculationExecutionCodeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCalculationExecutionCodeAsResult(new GetCalculationExecutionCodeOperationRequest
{
    XAmzTarget = XAmzTargetGetCalculationExecutionCode.AmazonAthenaGetCalculationExecutionCode,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCalculationExecutionCodeOperationRequest](src/AmazonAthena/Requests/Operations/GetCalculationExecutionCodeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetCalculationExecutionCodeError](src/AmazonAthena/Errors/GetCalculationExecutionCodeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCalculationExecutionCodeError&gt;&gt; GetCalculationExecutionCodeAsResult(GetCalculationExecutionCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCalculationExecutionStatus(GetCalculationExecutionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the status of a current calculation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetCalculationExecutionStatus(new GetCalculationExecutionStatusOperationRequest
    {
        XAmzTarget = XAmzTargetGetCalculationExecutionStatus.AmazonAthenaGetCalculationExecutionStatus,
    });
}
catch (ApiException<GetCalculationExecutionStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCalculationExecutionStatusAsResult(
    new GetCalculationExecutionStatusOperationRequest
    {
        XAmzTarget = XAmzTargetGetCalculationExecutionStatus.AmazonAthenaGetCalculationExecutionStatus,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCalculationExecutionStatusOperationRequest](src/AmazonAthena/Requests/Operations/GetCalculationExecutionStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetCalculationExecutionStatusError](src/AmazonAthena/Errors/GetCalculationExecutionStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCalculationExecutionStatusError&gt;&gt; GetCalculationExecutionStatusAsResult(GetCalculationExecutionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCapacityAssignmentConfiguration(GetCapacityAssignmentConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the capacity assignment configuration for a capacity reservation, if one exists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetCapacityAssignmentConfiguration(new GetCapacityAssignmentConfigurationRequest
    {
        XAmzTarget = XAmzTargetGetCapacityAssignmentConfiguration.AmazonAthenaGetCapacityAssignmentConfiguration,
    });
}
catch (ApiException<GetCapacityAssignmentConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCapacityAssignmentConfigurationAsResult(
    new GetCapacityAssignmentConfigurationRequest
    {
        XAmzTarget = XAmzTargetGetCapacityAssignmentConfiguration.AmazonAthenaGetCapacityAssignmentConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCapacityAssignmentConfigurationRequest](src/AmazonAthena/Requests/Operations/GetCapacityAssignmentConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetCapacityAssignmentConfigurationError](src/AmazonAthena/Errors/GetCapacityAssignmentConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCapacityAssignmentConfigurationError&gt;&gt; GetCapacityAssignmentConfigurationAsResult(GetCapacityAssignmentConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetQueryResults(GetQueryResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Streams the results of a single query execution specified by QueryExecutionId from the Athena query results location in Amazon S3. For more information, see Working with query results, recent queries, and output files in the Amazon Athena User Guide. This request does not execute the query but returns results. Use StartQueryExecution to run a query. To stream query results successfully, the IAM principal with permission to call GetQueryResults also must have permissions to the Amazon S3 GetObject action for the Athena query results location. IAM principals with permission to the Amazon S3 GetObject action for the query results location are able to retrieve query results from Amazon S3 even if permission to the GetQueryResults action is denied. To restrict user or role access, ensure that Amazon S3 permissions to the Athena query location are denied.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetQueryResults(new GetQueryResultsRequest
    {
        XAmzTarget = XAmzTargetGetQueryResults.AmazonAthenaGetQueryResults,
    });
}
catch (ApiException<GetQueryResultsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetQueryResultsAsResult(new GetQueryResultsRequest
{
    XAmzTarget = XAmzTargetGetQueryResults.AmazonAthenaGetQueryResults,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryResultsRequest](src/AmazonAthena/Requests/Operations/GetQueryResultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetQueryResultsError](src/AmazonAthena/Errors/GetQueryResultsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetQueryResultsError&gt;&gt; GetQueryResultsAsResult(GetQueryResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetQueryRuntimeStatistics(GetQueryRuntimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns query execution runtime statistics related to a single execution of a query if you have access to the workgroup in which the query ran. Statistics from the Timeline section of the response object are available as soon as QueryExecutionStatus$State is in a SUCCEEDED or FAILED state. The remaining non-timeline statistics in the response (like stage-level input and output row count and data size) are updated asynchronously and may not be available immediately after a query completes or, in some cases, may not be returned. The non-timeline statistics are also not included when a query has row-level filters defined in Lake Formation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetQueryRuntimeStatistics(new GetQueryRuntimeStatisticsRequest
    {
        XAmzTarget = XAmzTargetGetQueryRuntimeStatistics.AmazonAthenaGetQueryRuntimeStatistics,
    });
}
catch (ApiException<GetQueryRuntimeStatisticsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetQueryRuntimeStatisticsAsResult(new GetQueryRuntimeStatisticsRequest
{
    XAmzTarget = XAmzTargetGetQueryRuntimeStatistics.AmazonAthenaGetQueryRuntimeStatistics,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryRuntimeStatisticsRequest](src/AmazonAthena/Requests/Operations/GetQueryRuntimeStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetQueryRuntimeStatisticsError](src/AmazonAthena/Errors/GetQueryRuntimeStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetQueryRuntimeStatisticsError&gt;&gt; GetQueryRuntimeStatisticsAsResult(GetQueryRuntimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetResourceDashboard(GetResourceDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the Live UI/Persistence UI for a session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetResourceDashboard(new GetResourceDashboardOperationRequest
    {
        XAmzTarget = XAmzTargetGetResourceDashboard.AmazonAthenaGetResourceDashboard,
    });
}
catch (ApiException<GetResourceDashboardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetResourceDashboardAsResult(new GetResourceDashboardOperationRequest
{
    XAmzTarget = XAmzTargetGetResourceDashboard.AmazonAthenaGetResourceDashboard,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceDashboardOperationRequest](src/AmazonAthena/Requests/Operations/GetResourceDashboardOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetResourceDashboardError](src/AmazonAthena/Errors/GetResourceDashboardError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetResourceDashboardError&gt;&gt; GetResourceDashboardAsResult(GetResourceDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSessionEndpoint(GetSessionEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a connection endpoint and authentication token for a given session Id.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetSessionEndpoint(new GetSessionEndpointOperationRequest
    {
        XAmzTarget = XAmzTargetGetSessionEndpoint.AmazonAthenaGetSessionEndpoint,
    });
}
catch (ApiException<GetSessionEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSessionEndpointAsResult(new GetSessionEndpointOperationRequest
{
    XAmzTarget = XAmzTargetGetSessionEndpoint.AmazonAthenaGetSessionEndpoint,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionEndpointOperationRequest](src/AmazonAthena/Requests/Operations/GetSessionEndpointOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetSessionEndpointError](src/AmazonAthena/Errors/GetSessionEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetSessionEndpointError&gt;&gt; GetSessionEndpointAsResult(GetSessionEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSessionStatus(GetSessionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the current status of a session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetSessionStatus(new GetSessionStatusOperationRequest
    {
        XAmzTarget = XAmzTargetGetSessionStatus.AmazonAthenaGetSessionStatus,
    });
}
catch (ApiException<GetSessionStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSessionStatusAsResult(new GetSessionStatusOperationRequest
{
    XAmzTarget = XAmzTargetGetSessionStatus.AmazonAthenaGetSessionStatus,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionStatusOperationRequest](src/AmazonAthena/Requests/Operations/GetSessionStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetSessionStatusError](src/AmazonAthena/Errors/GetSessionStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetSessionStatusError&gt;&gt; GetSessionStatusAsResult(GetSessionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationDpuSizes(ListApplicationDpuSizesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the supported DPU sizes for the supported application runtimes (for example, Athena notebook version 1).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListApplicationDpuSizes(new ListApplicationDpuSizesRequest
    {
        XAmzTarget = XAmzTargetListApplicationDpuSizes.AmazonAthenaListApplicationDpuSizes,
    });
}
catch (ApiException<ListApplicationDpuSizesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListApplicationDpuSizesAsResult(new ListApplicationDpuSizesRequest
{
    XAmzTarget = XAmzTargetListApplicationDpuSizes.AmazonAthenaListApplicationDpuSizes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationDpuSizesRequest](src/AmazonAthena/Requests/Operations/ListApplicationDpuSizesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListApplicationDpuSizesError](src/AmazonAthena/Errors/ListApplicationDpuSizesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListApplicationDpuSizesError&gt;&gt; ListApplicationDpuSizesAsResult(ListApplicationDpuSizesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEngineVersions(ListEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of engine versions that are available to choose from, including the Auto option.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListEngineVersions(new ListEngineVersionsRequest
    {
        XAmzTarget = XAmzTargetListEngineVersions.AmazonAthenaListEngineVersions,
    });
}
catch (ApiException<ListEngineVersionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListEngineVersionsAsResult(new ListEngineVersionsRequest
{
    XAmzTarget = XAmzTargetListEngineVersions.AmazonAthenaListEngineVersions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEngineVersionsRequest](src/AmazonAthena/Requests/Operations/ListEngineVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListEngineVersionsError](src/AmazonAthena/Errors/ListEngineVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListEngineVersionsError&gt;&gt; ListEngineVersionsAsResult(ListEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListExecutors(ListExecutorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists, in descending order, the executors that joined a session. Newer executors are listed first; older executors are listed later. The result can be optionally filtered by state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListExecutors(new ListExecutorsOperationRequest
    {
        XAmzTarget = XAmzTargetListExecutors.AmazonAthenaListExecutors,
    });
}
catch (ApiException<ListExecutorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListExecutorsAsResult(new ListExecutorsOperationRequest
{
    XAmzTarget = XAmzTargetListExecutors.AmazonAthenaListExecutors,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListExecutorsOperationRequest](src/AmazonAthena/Requests/Operations/ListExecutorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListExecutorsError](src/AmazonAthena/Errors/ListExecutorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListExecutorsError&gt;&gt; ListExecutorsAsResult(ListExecutorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListNotebookSessions(ListNotebookSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists, in descending order, the sessions that have been created in a notebook that are in an active state like CREATING, CREATED, IDLE or BUSY. Newer sessions are listed first; older sessions are listed later.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListNotebookSessions(new ListNotebookSessionsOperationRequest
    {
        XAmzTarget = XAmzTargetListNotebookSessions.AmazonAthenaListNotebookSessions,
    });
}
catch (ApiException<ListNotebookSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListNotebookSessionsAsResult(new ListNotebookSessionsOperationRequest
{
    XAmzTarget = XAmzTargetListNotebookSessions.AmazonAthenaListNotebookSessions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNotebookSessionsOperationRequest](src/AmazonAthena/Requests/Operations/ListNotebookSessionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListNotebookSessionsError](src/AmazonAthena/Errors/ListNotebookSessionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListNotebookSessionsError&gt;&gt; ListNotebookSessionsAsResult(ListNotebookSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSystemTableStatuses(ListSystemTableStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the system tables that the account-level configuration activates, along with whether each is currently enabled. Because system tables are enabled at the account level, every entry reflects the same account-wide state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListSystemTableStatuses(new ListSystemTableStatusesRequest
    {
        XAmzTarget = XAmzTargetListSystemTableStatuses.AmazonAthenaListSystemTableStatuses,
    });
}
catch (ApiException<ListSystemTableStatusesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListSystemTableStatusesAsResult(new ListSystemTableStatusesRequest
{
    XAmzTarget = XAmzTargetListSystemTableStatuses.AmazonAthenaListSystemTableStatuses,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSystemTableStatusesRequest](src/AmazonAthena/Requests/Operations/ListSystemTableStatusesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListSystemTableStatusesError](src/AmazonAthena/Errors/ListSystemTableStatusesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSystemTableStatusesError&gt;&gt; ListSystemTableStatusesAsResult(ListSystemTableStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutCapacityAssignmentConfiguration(PutCapacityAssignmentConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Puts a new capacity assignment configuration for a specified capacity reservation. If a capacity assignment configuration already exists for the capacity reservation, replaces the existing capacity assignment configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutCapacityAssignmentConfiguration(new PutCapacityAssignmentConfigurationRequest
    {
        XAmzTarget = XAmzTargetPutCapacityAssignmentConfiguration.AmazonAthenaPutCapacityAssignmentConfiguration,
    });
}
catch (ApiException<PutCapacityAssignmentConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutCapacityAssignmentConfigurationAsResult(
    new PutCapacityAssignmentConfigurationRequest
    {
        XAmzTarget = XAmzTargetPutCapacityAssignmentConfiguration.AmazonAthenaPutCapacityAssignmentConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutCapacityAssignmentConfigurationRequest](src/AmazonAthena/Requests/Operations/PutCapacityAssignmentConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[PutCapacityAssignmentConfigurationError](src/AmazonAthena/Errors/PutCapacityAssignmentConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutCapacityAssignmentConfigurationError&gt;&gt; PutCapacityAssignmentConfigurationAsResult(PutCapacityAssignmentConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to an Athena resource. A tag is a label that you assign to a resource. Each tag consists of a key and an optional value, both of which you define. For example, you can use tags to categorize Athena workgroups, data catalogs, or capacity reservations by purpose, owner, or environment. Use a consistent set of tag keys to make it easier to search and filter the resources in your account. For best practices, see Tagging Best Practices. Tag keys can be from 1 to 128 UTF-8 Unicode characters, and tag values can be from 0 to 256 UTF-8 Unicode characters. Tags can use letters and numbers representable in UTF-8, and the following characters: + - = . _ : / @. Tag keys and values are case-sensitive. Tag keys must be unique per resource. If you specify more than one tag, separate them by commas.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceRequest
    {
        XAmzTarget = XAmzTargetTagResource.AmazonAthenaTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TagResourceAsResult(new TagResourceRequest
{
    XAmzTarget = XAmzTargetTagResource.AmazonAthenaTagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonAthena/Requests/Operations/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonAthena/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TerminateSession(TerminateSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Terminates an active session. A TerminateSession call on a session that is already inactive (for example, in a FAILED, TERMINATED or TERMINATING state) succeeds but has no effect. Calculations running in the session when TerminateSession is called are forcefully stopped, but may display as FAILED instead of STOPPED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TerminateSession(new TerminateSessionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaOperationsApi.AmazonAthenaTerminateSession,
    });
}
catch (ApiException<TerminateSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TerminateSessionAsResult(new TerminateSessionOperationRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaOperationsApi.AmazonAthenaTerminateSession,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TerminateSessionOperationRequest](src/AmazonAthena/Requests/Operations/TerminateSessionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[TerminateSessionError](src/AmazonAthena/Errors/TerminateSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TerminateSessionError&gt;&gt; TerminateSessionAsResult(TerminateSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from an Athena resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceRequest
    {
        XAmzTarget = XAmzTargetUntagResource.AmazonAthenaUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UntagResourceAsResult(new UntagResourceRequest
{
    XAmzTarget = XAmzTargetUntagResource.AmazonAthenaUntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonAthena/Requests/Operations/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonAthena/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PreparedStatements

> Source: [PreparedStatements](src/AmazonAthena/Api/PreparedStatements.cs)

<details>
<summary><code>Task BatchGetPreparedStatement(BatchGetPreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of a single prepared statement or a list of up to 256 prepared statements for the array of prepared statement names that you provide. Requires you to have access to the workgroup to which the prepared statements belong. If a prepared statement cannot be retrieved for the name specified, the statement is listed in UnprocessedPreparedStatementNames.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PreparedStatements.BatchGetPreparedStatement(new BatchGetPreparedStatementRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaPreparedStatementsApi.AmazonAthenaBatchGetPreparedStatement,
    });
}
catch (ApiException<BatchGetPreparedStatementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PreparedStatements.BatchGetPreparedStatementAsResult(new BatchGetPreparedStatementRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaPreparedStatementsApi.AmazonAthenaBatchGetPreparedStatement,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetPreparedStatementRequest](src/AmazonAthena/Requests/PreparedStatements/BatchGetPreparedStatementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[BatchGetPreparedStatementError](src/AmazonAthena/Errors/BatchGetPreparedStatementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetPreparedStatementError&gt;&gt; BatchGetPreparedStatementAsResult(BatchGetPreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePreparedStatement(CreatePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a prepared statement for use with SQL queries in Athena.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PreparedStatements.CreatePreparedStatement(new CreatePreparedStatementRequest
    {
        XAmzTarget = XAmzTargetCreatePreparedStatement.AmazonAthenaCreatePreparedStatement,
    });
}
catch (ApiException<CreatePreparedStatementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PreparedStatements.CreatePreparedStatementAsResult(new CreatePreparedStatementRequest
{
    XAmzTarget = XAmzTargetCreatePreparedStatement.AmazonAthenaCreatePreparedStatement,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePreparedStatementRequest](src/AmazonAthena/Requests/PreparedStatements/CreatePreparedStatementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[CreatePreparedStatementError](src/AmazonAthena/Errors/CreatePreparedStatementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePreparedStatementError&gt;&gt; CreatePreparedStatementAsResult(CreatePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePreparedStatement(DeletePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the prepared statement with the specified name from the specified workgroup.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PreparedStatements.DeletePreparedStatement(new DeletePreparedStatementRequest
    {
        XAmzTarget = XAmzTargetDeletePreparedStatement.AmazonAthenaDeletePreparedStatement,
    });
}
catch (ApiException<DeletePreparedStatementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PreparedStatements.DeletePreparedStatementAsResult(new DeletePreparedStatementRequest
{
    XAmzTarget = XAmzTargetDeletePreparedStatement.AmazonAthenaDeletePreparedStatement,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePreparedStatementRequest](src/AmazonAthena/Requests/PreparedStatements/DeletePreparedStatementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[DeletePreparedStatementError](src/AmazonAthena/Errors/DeletePreparedStatementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeletePreparedStatementError&gt;&gt; DeletePreparedStatementAsResult(DeletePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPreparedStatement(GetPreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the prepared statement with the specified name from the specified workgroup.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PreparedStatements.GetPreparedStatement(new GetPreparedStatementRequest
    {
        XAmzTarget = XAmzTargetGetPreparedStatement.AmazonAthenaGetPreparedStatement,
    });
}
catch (ApiException<GetPreparedStatementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PreparedStatements.GetPreparedStatementAsResult(new GetPreparedStatementRequest
{
    XAmzTarget = XAmzTargetGetPreparedStatement.AmazonAthenaGetPreparedStatement,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPreparedStatementRequest](src/AmazonAthena/Requests/PreparedStatements/GetPreparedStatementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetPreparedStatementError](src/AmazonAthena/Errors/GetPreparedStatementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPreparedStatementError&gt;&gt; GetPreparedStatementAsResult(GetPreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPreparedStatements(ListPreparedStatementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the prepared statements in the specified workgroup.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PreparedStatements.ListPreparedStatements(new ListPreparedStatementsRequest
    {
        XAmzTarget = XAmzTargetListPreparedStatements.AmazonAthenaListPreparedStatements,
    });
}
catch (ApiException<ListPreparedStatementsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PreparedStatements.ListPreparedStatementsAsResult(new ListPreparedStatementsRequest
{
    XAmzTarget = XAmzTargetListPreparedStatements.AmazonAthenaListPreparedStatements,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPreparedStatementsRequest](src/AmazonAthena/Requests/PreparedStatements/ListPreparedStatementsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListPreparedStatementsError](src/AmazonAthena/Errors/ListPreparedStatementsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPreparedStatementsError&gt;&gt; ListPreparedStatementsAsResult(ListPreparedStatementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePreparedStatement(UpdatePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a prepared statement.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PreparedStatements.UpdatePreparedStatement(new UpdatePreparedStatementRequest
    {
        XAmzTarget = XAmzTargetUpdatePreparedStatement.AmazonAthenaUpdatePreparedStatement,
    });
}
catch (ApiException<UpdatePreparedStatementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PreparedStatements.UpdatePreparedStatementAsResult(new UpdatePreparedStatementRequest
{
    XAmzTarget = XAmzTargetUpdatePreparedStatement.AmazonAthenaUpdatePreparedStatement,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePreparedStatementRequest](src/AmazonAthena/Requests/PreparedStatements/UpdatePreparedStatementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[UpdatePreparedStatementError](src/AmazonAthena/Errors/UpdatePreparedStatementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdatePreparedStatementError&gt;&gt; UpdatePreparedStatementAsResult(UpdatePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## QueryExecutions

> Source: [QueryExecutions](src/AmazonAthena/Api/QueryExecutions.cs)

<details>
<summary><code>Task BatchGetQueryExecution(BatchGetQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of a single query execution or a list of up to 50 query executions, which you provide as an array of query execution ID strings. Requires you to have access to the workgroup in which the queries ran. To get a list of query execution IDs, use ListQueryExecutionsInput$WorkGroup. Query executions differ from named (saved) queries. Use BatchGetNamedQueryInput to get details about named queries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryExecutions.BatchGetQueryExecution(new BatchGetQueryExecutionRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaQueryExecutionsApi.AmazonAthenaBatchGetQueryExecution,
    });
}
catch (ApiException<BatchGetQueryExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueryExecutions.BatchGetQueryExecutionAsResult(new BatchGetQueryExecutionRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaQueryExecutionsApi.AmazonAthenaBatchGetQueryExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetQueryExecutionRequest](src/AmazonAthena/Requests/QueryExecutions/BatchGetQueryExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[BatchGetQueryExecutionError](src/AmazonAthena/Errors/BatchGetQueryExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetQueryExecutionError&gt;&gt; BatchGetQueryExecutionAsResult(BatchGetQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetQueryExecution(GetQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a single execution of a query if you have access to the workgroup in which the query ran. Each time a query executes, information about the query execution is saved with a unique ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryExecutions.GetQueryExecution(new GetQueryExecutionRequest
    {
        XAmzTarget = XAmzTargetGetQueryExecution.AmazonAthenaGetQueryExecution,
    });
}
catch (ApiException<GetQueryExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueryExecutions.GetQueryExecutionAsResult(new GetQueryExecutionRequest
{
    XAmzTarget = XAmzTargetGetQueryExecution.AmazonAthenaGetQueryExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryExecutionRequest](src/AmazonAthena/Requests/QueryExecutions/GetQueryExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetQueryExecutionError](src/AmazonAthena/Errors/GetQueryExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetQueryExecutionError&gt;&gt; GetQueryExecutionAsResult(GetQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetQueryResults2(GetQueryResults2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Streams the results of a single query execution specified by QueryExecutionId from the Athena query results location in Amazon S3. For more information, see Working with query results, recent queries, and output files in the Amazon Athena User Guide. This request does not execute the query but returns results. Use StartQueryExecution to run a query. To stream query results successfully, the IAM principal with permission to call GetQueryResults also must have permissions to the Amazon S3 GetObject action for the Athena query results location. IAM principals with permission to the Amazon S3 GetObject action for the query results location are able to retrieve query results from Amazon S3 even if permission to the GetQueryResults action is denied. To restrict user or role access, ensure that Amazon S3 permissions to the Athena query location are denied.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryExecutions.GetQueryResults2(new GetQueryResults2Request
    {
        XAmzTarget = XAmzTargetGetQueryResults.AmazonAthenaGetQueryResults,
    });
}
catch (ApiException<GetQueryResults2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueryExecutions.GetQueryResults2AsResult(new GetQueryResults2Request
{
    XAmzTarget = XAmzTargetGetQueryResults.AmazonAthenaGetQueryResults,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryResults2Request](src/AmazonAthena/Requests/QueryExecutions/GetQueryResults2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetQueryResults2Error](src/AmazonAthena/Errors/GetQueryResults2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetQueryResults2Error&gt;&gt; GetQueryResults2AsResult(GetQueryResults2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetQueryRuntimeStatistics2(GetQueryRuntimeStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns query execution runtime statistics related to a single execution of a query if you have access to the workgroup in which the query ran. Statistics from the Timeline section of the response object are available as soon as QueryExecutionStatus$State is in a SUCCEEDED or FAILED state. The remaining non-timeline statistics in the response (like stage-level input and output row count and data size) are updated asynchronously and may not be available immediately after a query completes or, in some cases, may not be returned. The non-timeline statistics are also not included when a query has row-level filters defined in Lake Formation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryExecutions.GetQueryRuntimeStatistics2(new GetQueryRuntimeStatistics2Request
    {
        XAmzTarget = XAmzTargetGetQueryRuntimeStatistics.AmazonAthenaGetQueryRuntimeStatistics,
    });
}
catch (ApiException<GetQueryRuntimeStatistics2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueryExecutions.GetQueryRuntimeStatistics2AsResult(new GetQueryRuntimeStatistics2Request
{
    XAmzTarget = XAmzTargetGetQueryRuntimeStatistics.AmazonAthenaGetQueryRuntimeStatistics,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryRuntimeStatistics2Request](src/AmazonAthena/Requests/QueryExecutions/GetQueryRuntimeStatistics2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetQueryRuntimeStatistics2Error](src/AmazonAthena/Errors/GetQueryRuntimeStatistics2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetQueryRuntimeStatistics2Error&gt;&gt; GetQueryRuntimeStatistics2AsResult(GetQueryRuntimeStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListQueryExecutions(ListQueryExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a list of available query execution IDs for the queries in the specified workgroup. Athena keeps a query history for 45 days. If a workgroup is not specified, returns a list of query execution IDs for the primary workgroup. Requires you to have access to the workgroup in which the queries ran.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryExecutions.ListQueryExecutions(new ListQueryExecutionsRequest
    {
        XAmzTarget = XAmzTargetListQueryExecutions.AmazonAthenaListQueryExecutions,
    });
}
catch (ApiException<ListQueryExecutionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueryExecutions.ListQueryExecutionsAsResult(new ListQueryExecutionsRequest
{
    XAmzTarget = XAmzTargetListQueryExecutions.AmazonAthenaListQueryExecutions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQueryExecutionsRequest](src/AmazonAthena/Requests/QueryExecutions/ListQueryExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListQueryExecutionsError](src/AmazonAthena/Errors/ListQueryExecutionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListQueryExecutionsError&gt;&gt; ListQueryExecutionsAsResult(ListQueryExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartQueryExecution(StartQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Runs the SQL query statements contained in the Query. Requires you to have access to the workgroup in which the query ran. Running queries against an external catalog requires GetDataCatalog permission to the catalog. For code samples using the Amazon Web Services SDK for Java, see Examples and Code Samples in the Amazon Athena User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryExecutions.StartQueryExecution(new StartQueryExecutionRequest
    {
        XAmzTarget = XAmzTargetStartQueryExecution.AmazonAthenaStartQueryExecution,
    });
}
catch (ApiException<StartQueryExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueryExecutions.StartQueryExecutionAsResult(new StartQueryExecutionRequest
{
    XAmzTarget = XAmzTargetStartQueryExecution.AmazonAthenaStartQueryExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartQueryExecutionRequest](src/AmazonAthena/Requests/QueryExecutions/StartQueryExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[StartQueryExecutionError](src/AmazonAthena/Errors/StartQueryExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartQueryExecutionError&gt;&gt; StartQueryExecutionAsResult(StartQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopQueryExecution(StopQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a query execution. Requires you to have access to the workgroup in which the query ran.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryExecutions.StopQueryExecution(new StopQueryExecutionRequest
    {
        XAmzTarget = XAmzTargetStopQueryExecution.AmazonAthenaStopQueryExecution,
    });
}
catch (ApiException<StopQueryExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueryExecutions.StopQueryExecutionAsResult(new StopQueryExecutionRequest
{
    XAmzTarget = XAmzTargetStopQueryExecution.AmazonAthenaStopQueryExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopQueryExecutionRequest](src/AmazonAthena/Requests/QueryExecutions/StopQueryExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[StopQueryExecutionError](src/AmazonAthena/Errors/StopQueryExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopQueryExecutionError&gt;&gt; StopQueryExecutionAsResult(StopQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Session

> Source: [Session](src/AmazonAthena/Api/Session.cs)

<details>
<summary><code>Task GetSession(GetSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the full details of a previously created session, including the session status and configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Session.GetSession(new GetSessionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaSessionApi.AmazonAthenaGetSession,
    });
}
catch (ApiException<GetSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Session.GetSessionAsResult(new GetSessionOperationRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaSessionApi.AmazonAthenaGetSession,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionOperationRequest](src/AmazonAthena/Requests/Session/GetSessionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetSessionError](src/AmazonAthena/Errors/GetSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetSessionError&gt;&gt; GetSessionAsResult(GetSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSessions(ListSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the sessions in a workgroup that are in an active state like CREATING, CREATED, IDLE, or BUSY. Newer sessions are listed first; older sessions are listed later.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Session.ListSessions(new ListSessionsOperationRequest
    {
        XAmzTarget = XAmzTargetListSessions.AmazonAthenaListSessions,
    });
}
catch (ApiException<ListSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Session.ListSessionsAsResult(new ListSessionsOperationRequest
{
    XAmzTarget = XAmzTargetListSessions.AmazonAthenaListSessions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSessionsOperationRequest](src/AmazonAthena/Requests/Session/ListSessionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListSessionsError](src/AmazonAthena/Errors/ListSessionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSessionsError&gt;&gt; ListSessionsAsResult(ListSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartSession(StartSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a session for running calculations within a workgroup. The session is ready when it reaches an IDLE state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Session.StartSession(new StartSessionOperationRequest
    {
        XAmzTarget = XAmzTargetStartSession.AmazonAthenaStartSession,
    });
}
catch (ApiException<StartSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Session.StartSessionAsResult(new StartSessionOperationRequest
{
    XAmzTarget = XAmzTargetStartSession.AmazonAthenaStartSession,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartSessionOperationRequest](src/AmazonAthena/Requests/Session/StartSessionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[StartSessionError](src/AmazonAthena/Errors/StartSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartSessionError&gt;&gt; StartSessionAsResult(StartSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SystemTableConfiguration

> Source: [SystemTableConfiguration](src/AmazonAthena/Api/SystemTableConfiguration.cs)

<details>
<summary><code>Task CreateSystemTableConfiguration(CreateSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables system tables for the current account. System tables are enabled or disabled for the entire account: creating this configuration enables them. If a configuration already exists, use UpdateSystemTableConfiguration to update it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SystemTableConfiguration.CreateSystemTableConfiguration(new CreateSystemTableConfigurationRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaSystemTableConfigurationApi.AmazonAthenaCreateSystemTableConfiguration,
    });
}
catch (ApiException<CreateSystemTableConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SystemTableConfiguration.CreateSystemTableConfigurationAsResult(
    new CreateSystemTableConfigurationRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaSystemTableConfigurationApi.AmazonAthenaCreateSystemTableConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSystemTableConfigurationRequest](src/AmazonAthena/Requests/SystemTableConfiguration/CreateSystemTableConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[CreateSystemTableConfigurationError](src/AmazonAthena/Errors/CreateSystemTableConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateSystemTableConfigurationError&gt;&gt; CreateSystemTableConfigurationAsResult(CreateSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSystemTableConfiguration(DeleteSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables system tables for the current account by deleting the account-level configuration. If the configuration doesn't exist, the operation succeeds without making any changes. The system table and previously published data are left intact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SystemTableConfiguration.DeleteSystemTableConfiguration(new DeleteSystemTableConfigurationRequest
    {
        XAmzTarget = XAmzTargetDeleteSystemTableConfiguration.AmazonAthenaDeleteSystemTableConfiguration,
    });
}
catch (ApiException<DeleteSystemTableConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SystemTableConfiguration.DeleteSystemTableConfigurationAsResult(
    new DeleteSystemTableConfigurationRequest
    {
        XAmzTarget = XAmzTargetDeleteSystemTableConfiguration.AmazonAthenaDeleteSystemTableConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSystemTableConfigurationRequest](src/AmazonAthena/Requests/SystemTableConfiguration/DeleteSystemTableConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[DeleteSystemTableConfigurationError](src/AmazonAthena/Errors/DeleteSystemTableConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteSystemTableConfigurationError&gt;&gt; DeleteSystemTableConfigurationAsResult(DeleteSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSystemTableConfiguration(GetSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the account-level system tables configuration. Fails with a ResourceNotFoundException if system tables are not enabled for the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SystemTableConfiguration.GetSystemTableConfiguration(new GetSystemTableConfigurationRequest
    {
        XAmzTarget = XAmzTargetGetSystemTableConfiguration.AmazonAthenaGetSystemTableConfiguration,
    });
}
catch (ApiException<GetSystemTableConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SystemTableConfiguration.GetSystemTableConfigurationAsResult(
    new GetSystemTableConfigurationRequest
    {
        XAmzTarget = XAmzTargetGetSystemTableConfiguration.AmazonAthenaGetSystemTableConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSystemTableConfigurationRequest](src/AmazonAthena/Requests/SystemTableConfiguration/GetSystemTableConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetSystemTableConfigurationError](src/AmazonAthena/Errors/GetSystemTableConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetSystemTableConfigurationError&gt;&gt; GetSystemTableConfigurationAsResult(GetSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateSystemTableConfiguration(UpdateSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the account-level system tables configuration. If no configuration exists, use CreateSystemTableConfiguration to create one. Fields that you omit retain their current values.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SystemTableConfiguration.UpdateSystemTableConfiguration(new UpdateSystemTableConfigurationRequest
    {
        XAmzTarget = XAmzTargetUpdateSystemTableConfiguration.AmazonAthenaUpdateSystemTableConfiguration,
    });
}
catch (ApiException<UpdateSystemTableConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SystemTableConfiguration.UpdateSystemTableConfigurationAsResult(
    new UpdateSystemTableConfigurationRequest
    {
        XAmzTarget = XAmzTargetUpdateSystemTableConfiguration.AmazonAthenaUpdateSystemTableConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSystemTableConfigurationRequest](src/AmazonAthena/Requests/SystemTableConfiguration/UpdateSystemTableConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[UpdateSystemTableConfigurationError](src/AmazonAthena/Errors/UpdateSystemTableConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateSystemTableConfigurationError&gt;&gt; UpdateSystemTableConfigurationAsResult(UpdateSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TableMetadataApi

> Source: [TableMetadataApi](src/AmazonAthena/Api/TableMetadataApi.cs)

<details>
<summary><code>Task GetTableMetadata(GetTableMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns table metadata for the specified catalog, database, and table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TableMetadataApi.GetTableMetadata(new GetTableMetadataRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaTableMetadataApi.AmazonAthenaGetTableMetadata,
    });
}
catch (ApiException<GetTableMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TableMetadataApi.GetTableMetadataAsResult(new GetTableMetadataRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaTableMetadataApi.AmazonAthenaGetTableMetadata,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTableMetadataRequest](src/AmazonAthena/Requests/TableMetadataApi/GetTableMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetTableMetadataError](src/AmazonAthena/Errors/GetTableMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetTableMetadataError&gt;&gt; GetTableMetadataAsResult(GetTableMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTableMetadata(ListTableMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the metadata for the tables in the specified data catalog database.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TableMetadataApi.ListTableMetadata(new ListTableMetadataRequest
    {
        XAmzTarget = XAmzTargetListTableMetadata.AmazonAthenaListTableMetadata,
    });
}
catch (ApiException<ListTableMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TableMetadataApi.ListTableMetadataAsResult(new ListTableMetadataRequest
{
    XAmzTarget = XAmzTargetListTableMetadata.AmazonAthenaListTableMetadata,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTableMetadataRequest](src/AmazonAthena/Requests/TableMetadataApi/ListTableMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListTableMetadataError](src/AmazonAthena/Errors/ListTableMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTableMetadataError&gt;&gt; ListTableMetadataAsResult(ListTableMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonAthena/Api/Tags.cs)

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags associated with an Athena resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaTagsApi.AmazonAthenaListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaTagsApi.AmazonAthenaListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonAthena/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonAthena/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to an Athena resource. A tag is a label that you assign to a resource. Each tag consists of a key and an optional value, both of which you define. For example, you can use tags to categorize Athena workgroups, data catalogs, or capacity reservations by purpose, owner, or environment. Use a consistent set of tag keys to make it easier to search and filter the resources in your account. For best practices, see Tagging Best Practices. Tag keys can be from 1 to 128 UTF-8 Unicode characters, and tag values can be from 0 to 256 UTF-8 Unicode characters. Tags can use letters and numbers representable in UTF-8, and the following characters: + - = . _ : / @. Tag keys and values are case-sensitive. Tag keys must be unique per resource. If you specify more than one tag, separate them by commas.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.TagResource2(new TagResource2Request
    {
        XAmzTarget = XAmzTargetTagResource.AmazonAthenaTagResource,
    });
}
catch (ApiException<TagResource2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResource2AsResult(new TagResource2Request
{
    XAmzTarget = XAmzTargetTagResource.AmazonAthenaTagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource2Request](src/AmazonAthena/Requests/Tags/TagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[TagResource2Error](src/AmazonAthena/Errors/TagResource2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResource2Error&gt;&gt; TagResource2AsResult(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from an Athena resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.UntagResource2(new UntagResource2Request
    {
        XAmzTarget = XAmzTargetUntagResource.AmazonAthenaUntagResource,
    });
}
catch (ApiException<UntagResource2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResource2AsResult(new UntagResource2Request
{
    XAmzTarget = XAmzTargetUntagResource.AmazonAthenaUntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource2Request](src/AmazonAthena/Requests/Tags/UntagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[UntagResource2Error](src/AmazonAthena/Errors/UntagResource2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResource2Error&gt;&gt; UntagResource2AsResult(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WorkGroups

> Source: [WorkGroups](src/AmazonAthena/Api/WorkGroups.cs)

<details>
<summary><code>Task CreateWorkGroup(CreateWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a workgroup with the specified name. A workgroup can be an Apache Spark enabled workgroup or an Athena SQL workgroup.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WorkGroups.CreateWorkGroup(new CreateWorkGroupRequest
    {
        XAmzTarget = XAmzTargetAmazonAthenaWorkGroupsApi.AmazonAthenaCreateWorkGroup,
    });
}
catch (ApiException<CreateWorkGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkGroups.CreateWorkGroupAsResult(new CreateWorkGroupRequest
{
    XAmzTarget = XAmzTargetAmazonAthenaWorkGroupsApi.AmazonAthenaCreateWorkGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWorkGroupRequest](src/AmazonAthena/Requests/WorkGroups/CreateWorkGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[CreateWorkGroupError](src/AmazonAthena/Errors/CreateWorkGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateWorkGroupError&gt;&gt; CreateWorkGroupAsResult(CreateWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteWorkGroup(DeleteWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the workgroup with the specified name. The primary workgroup cannot be deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WorkGroups.DeleteWorkGroup(new DeleteWorkGroupRequest
    {
        XAmzTarget = XAmzTargetDeleteWorkGroup.AmazonAthenaDeleteWorkGroup,
    });
}
catch (ApiException<DeleteWorkGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkGroups.DeleteWorkGroupAsResult(new DeleteWorkGroupRequest
{
    XAmzTarget = XAmzTargetDeleteWorkGroup.AmazonAthenaDeleteWorkGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWorkGroupRequest](src/AmazonAthena/Requests/WorkGroups/DeleteWorkGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[DeleteWorkGroupError](src/AmazonAthena/Errors/DeleteWorkGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteWorkGroupError&gt;&gt; DeleteWorkGroupAsResult(DeleteWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetWorkGroup(GetWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the workgroup with the specified name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WorkGroups.GetWorkGroup(new GetWorkGroupRequest
    {
        XAmzTarget = XAmzTargetGetWorkGroup.AmazonAthenaGetWorkGroup,
    });
}
catch (ApiException<GetWorkGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkGroups.GetWorkGroupAsResult(new GetWorkGroupRequest
{
    XAmzTarget = XAmzTargetGetWorkGroup.AmazonAthenaGetWorkGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkGroupRequest](src/AmazonAthena/Requests/WorkGroups/GetWorkGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[GetWorkGroupError](src/AmazonAthena/Errors/GetWorkGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetWorkGroupError&gt;&gt; GetWorkGroupAsResult(GetWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListWorkGroups(ListWorkGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists available workgroups for the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WorkGroups.ListWorkGroups(new ListWorkGroupsRequest
    {
        XAmzTarget = XAmzTargetListWorkGroups.AmazonAthenaListWorkGroups,
    });
}
catch (ApiException<ListWorkGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkGroups.ListWorkGroupsAsResult(new ListWorkGroupsRequest
{
    XAmzTarget = XAmzTargetListWorkGroups.AmazonAthenaListWorkGroups,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkGroupsRequest](src/AmazonAthena/Requests/WorkGroups/ListWorkGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[ListWorkGroupsError](src/AmazonAthena/Errors/ListWorkGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListWorkGroupsError&gt;&gt; ListWorkGroupsAsResult(ListWorkGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateWorkGroup(UpdateWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the workgroup with the specified name. The workgroup's name cannot be changed. Only ConfigurationUpdates can be specified.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WorkGroups.UpdateWorkGroup(new UpdateWorkGroupRequest
    {
        XAmzTarget = XAmzTargetUpdateWorkGroup.AmazonAthenaUpdateWorkGroup,
    });
}
catch (ApiException<UpdateWorkGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkGroups.UpdateWorkGroupAsResult(new UpdateWorkGroupRequest
{
    XAmzTarget = XAmzTargetUpdateWorkGroup.AmazonAthenaUpdateWorkGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkGroupRequest](src/AmazonAthena/Requests/WorkGroups/UpdateWorkGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonAthena/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkGroupError](src/AmazonAthena/Errors/UpdateWorkGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateWorkGroupError&gt;&gt; UpdateWorkGroupAsResult(UpdateWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

