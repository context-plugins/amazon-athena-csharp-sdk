<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonAthena/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonAthena/Requests/Tags/ListTagsForResourceRequest.cs` |
| `XAmzTargetAmazonAthenaTagsApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaTagsApi.cs` |
| `ListTagsForResourceError` | `src/AmazonAthena/Errors/ListTagsForResourceError.cs` |

### TagResource2

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResource2Error>> TagResource2AsResult(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource2Request` | `src/AmazonAthena/Requests/Tags/TagResource2Request.cs` |
| `XAmzTargetTagResource` | `src/AmazonAthena/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResource2Error` | `src/AmazonAthena/Errors/TagResource2Error.cs` |

### UntagResource2

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResource2Error>> UntagResource2AsResult(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource2Request` | `src/AmazonAthena/Requests/Tags/UntagResource2Request.cs` |
| `XAmzTargetUntagResource` | `src/AmazonAthena/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResource2Error` | `src/AmazonAthena/Errors/UntagResource2Error.cs` |

