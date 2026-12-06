using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The status of the creation or deletion of the data catalog. The LAMBDA, GLUE, and HIVE data catalog types are created synchronously. Their status is either CREATE_COMPLETE or CREATE_FAILED. The FEDERATED data catalog type is created asynchronously. Data catalog creation status: CREATE_IN_PROGRESS: Federated data catalog creation in progress. CREATE_COMPLETE: Data catalog creation complete. CREATE_FAILED: Data catalog could not be created. CREATE_FAILED_CLEANUP_IN_PROGRESS: Federated data catalog creation failed and is being removed. CREATE_FAILED_CLEANUP_COMPLETE: Federated data catalog creati
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonAthenaDataCatalogsApi>))]
public sealed class StatusAmazonAthenaDataCatalogsApi : OpenStringEnum<StatusAmazonAthenaDataCatalogsApi>
{
    private StatusAmazonAthenaDataCatalogsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonAthenaDataCatalogsApi CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StatusAmazonAthenaDataCatalogsApi CreateComplete = new("CREATE_COMPLETE");

    public static readonly StatusAmazonAthenaDataCatalogsApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAmazonAthenaDataCatalogsApi CreateFailedCleanupInProgress = new(
        "CREATE_FAILED_CLEANUP_IN_PROGRESS");

    public static readonly StatusAmazonAthenaDataCatalogsApi CreateFailedCleanupComplete = new(
        "CREATE_FAILED_CLEANUP_COMPLETE");

    public static readonly StatusAmazonAthenaDataCatalogsApi CreateFailedCleanupFailed = new(
        "CREATE_FAILED_CLEANUP_FAILED");

    public static readonly StatusAmazonAthenaDataCatalogsApi DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StatusAmazonAthenaDataCatalogsApi DeleteComplete = new("DELETE_COMPLETE");

    public static readonly StatusAmazonAthenaDataCatalogsApi DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onCreateFailedCleanupInProgress,
        Func<TResult> onCreateFailedCleanupComplete,
        Func<TResult> onCreateFailedCleanupFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == CreateFailedCleanupInProgress => onCreateFailedCleanupInProgress(),
            _ when this == CreateFailedCleanupComplete => onCreateFailedCleanupComplete(),
            _ when this == CreateFailedCleanupFailed => onCreateFailedCleanupFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateComplete,
        Action onCreateFailed,
        Action onCreateFailedCleanupInProgress,
        Action onCreateFailedCleanupComplete,
        Action onCreateFailedCleanupFailed,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == CreateFailedCleanupInProgress) onCreateFailedCleanupInProgress();
        else if (this == CreateFailedCleanupComplete) onCreateFailedCleanupComplete();
        else if (this == CreateFailedCleanupFailed) onCreateFailedCleanupFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
