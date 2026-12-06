using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// CREATING - The calculation is in the process of being created. CREATED - The calculation has been created and is ready to run. QUEUED - The calculation has been queued for processing. RUNNING - The calculation is running. CANCELING - A request to cancel the calculation has been received and the system is working to stop it. CANCELED - The calculation is no longer running as the result of a cancel request. COMPLETED - The calculation has completed without error. FAILED - The calculation failed and is no longer running.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateVariantHvjxbm>))]
public sealed class StateVariantHvjxbm : OpenStringEnum<StateVariantHvjxbm>
{
    private StateVariantHvjxbm(string value) : base(value)
    {
    }

    public static readonly StateVariantHvjxbm Creating = new("CREATING");

    public static readonly StateVariantHvjxbm Created = new("CREATED");

    public static readonly StateVariantHvjxbm Queued = new("QUEUED");

    public static readonly StateVariantHvjxbm Running = new("RUNNING");

    public static readonly StateVariantHvjxbm Canceling = new("CANCELING");

    public static readonly StateVariantHvjxbm Canceled = new("CANCELED");

    public static readonly StateVariantHvjxbm Completed = new("COMPLETED");

    public static readonly StateVariantHvjxbm Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreated,
        Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onCanceling,
        Func<TResult> onCanceled,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Created => onCreated(),
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Canceling => onCanceling(),
            _ when this == Canceled => onCanceled(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreated,
        Action onQueued,
        Action onRunning,
        Action onCanceling,
        Action onCanceled,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Created) onCreated();
        else if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Canceling) onCanceling();
        else if (this == Canceled) onCanceled();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
