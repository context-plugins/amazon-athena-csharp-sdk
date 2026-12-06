using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartCalculationExecution>))]
public sealed class XAmzTargetStartCalculationExecution : OpenStringEnum<XAmzTargetStartCalculationExecution>
{
    private XAmzTargetStartCalculationExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartCalculationExecution AmazonAthenaStartCalculationExecution = new(
        "AmazonAthena.StartCalculationExecution");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaStartCalculationExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaStartCalculationExecution => onAmazonAthenaStartCalculationExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaStartCalculationExecution, Action<string> otherwise)
    {
        if (this == AmazonAthenaStartCalculationExecution) onAmazonAthenaStartCalculationExecution();
        else otherwise(Value);
    }
}
