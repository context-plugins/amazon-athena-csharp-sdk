using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopCalculationExecution>))]
public sealed class XAmzTargetStopCalculationExecution : OpenStringEnum<XAmzTargetStopCalculationExecution>
{
    private XAmzTargetStopCalculationExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopCalculationExecution AmazonAthenaStopCalculationExecution = new(
        "AmazonAthena.StopCalculationExecution");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaStopCalculationExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaStopCalculationExecution => onAmazonAthenaStopCalculationExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaStopCalculationExecution, Action<string> otherwise)
    {
        if (this == AmazonAthenaStopCalculationExecution) onAmazonAthenaStopCalculationExecution();
        else otherwise(Value);
    }
}
