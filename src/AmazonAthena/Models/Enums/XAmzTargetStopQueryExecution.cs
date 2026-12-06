using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopQueryExecution>))]
public sealed class XAmzTargetStopQueryExecution : OpenStringEnum<XAmzTargetStopQueryExecution>
{
    private XAmzTargetStopQueryExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopQueryExecution AmazonAthenaStopQueryExecution = new(
        "AmazonAthena.StopQueryExecution");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaStopQueryExecution, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaStopQueryExecution => onAmazonAthenaStopQueryExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaStopQueryExecution, Action<string> otherwise)
    {
        if (this == AmazonAthenaStopQueryExecution) onAmazonAthenaStopQueryExecution();
        else otherwise(Value);
    }
}
