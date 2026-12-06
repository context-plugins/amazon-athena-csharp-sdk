using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// A filter for a specific executor state. A description of each state follows. CREATING - The executor is being started, including acquiring resources. CREATED - The executor has been started. REGISTERED - The executor has been registered. TERMINATING - The executor is in the process of shutting down. TERMINATED - The executor is no longer running. FAILED - Due to a failure, the executor is no longer running.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutorStateFilter>))]
public sealed class ExecutorStateFilter : OpenStringEnum<ExecutorStateFilter>
{
    private ExecutorStateFilter(string value) : base(value)
    {
    }

    public static readonly ExecutorStateFilter Creating = new("CREATING");

    public static readonly ExecutorStateFilter Created = new("CREATED");

    public static readonly ExecutorStateFilter Registered = new("REGISTERED");

    public static readonly ExecutorStateFilter Terminating = new("TERMINATING");

    public static readonly ExecutorStateFilter Terminated = new("TERMINATED");

    public static readonly ExecutorStateFilter Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreated,
        Func<TResult> onRegistered,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Created => onCreated(),
            _ when this == Registered => onRegistered(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreated,
        Action onRegistered,
        Action onTerminating,
        Action onTerminated,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Created) onCreated();
        else if (this == Registered) onRegistered();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
