using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCalculationExecutions>))]
public sealed class XAmzTargetListCalculationExecutions : OpenStringEnum<XAmzTargetListCalculationExecutions>
{
    private XAmzTargetListCalculationExecutions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCalculationExecutions AmazonAthenaListCalculationExecutions = new(
        "AmazonAthena.ListCalculationExecutions");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListCalculationExecutions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListCalculationExecutions => onAmazonAthenaListCalculationExecutions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListCalculationExecutions, Action<string> otherwise)
    {
        if (this == AmazonAthenaListCalculationExecutions) onAmazonAthenaListCalculationExecutions();
        else otherwise(Value);
    }
}
