using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The type of executor used for the application (COORDINATOR, GATEWAY, or WORKER).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutorType>))]
public sealed class ExecutorType : OpenStringEnum<ExecutorType>
{
    private ExecutorType(string value) : base(value)
    {
    }

    public static readonly ExecutorType Coordinator = new("COORDINATOR");

    public static readonly ExecutorType Gateway = new("GATEWAY");

    public static readonly ExecutorType Worker = new("WORKER");

    public TResult Match<TResult>(Func<TResult> onCoordinator,
        Func<TResult> onGateway,
        Func<TResult> onWorker,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Coordinator => onCoordinator(),
            _ when this == Gateway => onGateway(),
            _ when this == Worker => onWorker(),
            _ => otherwise(Value)
        };

    public void Match(Action onCoordinator, Action onGateway, Action onWorker, Action<string> otherwise)
    {
        if (this == Coordinator) onCoordinator();
        else if (this == Gateway) onGateway();
        else if (this == Worker) onWorker();
        else otherwise(Value);
    }
}
