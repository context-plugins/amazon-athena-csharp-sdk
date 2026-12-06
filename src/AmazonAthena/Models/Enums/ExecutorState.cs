using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The processing state of the executor. A description of each state follows. CREATING - The executor is being started, including acquiring resources. CREATED - The executor has been started. REGISTERED - The executor has been registered. TERMINATING - The executor is in the process of shutting down. TERMINATED - The executor is no longer running. FAILED - Due to a failure, the executor is no longer running.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutorState>))]
public sealed class ExecutorState : OpenStringEnum<ExecutorState>
{
    private ExecutorState(string value) : base(value)
    {
    }

    public static readonly ExecutorState Creating = new("CREATING");

    public static readonly ExecutorState Created = new("CREATED");

    public static readonly ExecutorState Registered = new("REGISTERED");

    public static readonly ExecutorState Terminating = new("TERMINATING");

    public static readonly ExecutorState Terminated = new("TERMINATED");

    public static readonly ExecutorState Failed = new("FAILED");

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
