using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCalculationExecutionCode>))]
public sealed class XAmzTargetGetCalculationExecutionCode : OpenStringEnum<XAmzTargetGetCalculationExecutionCode>
{
    private XAmzTargetGetCalculationExecutionCode(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCalculationExecutionCode AmazonAthenaGetCalculationExecutionCode = new(
        "AmazonAthena.GetCalculationExecutionCode");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetCalculationExecutionCode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetCalculationExecutionCode => onAmazonAthenaGetCalculationExecutionCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetCalculationExecutionCode, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetCalculationExecutionCode) onAmazonAthenaGetCalculationExecutionCode();
        else otherwise(Value);
    }
}
