using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCalculationExecutionStatus>))]
public sealed class XAmzTargetGetCalculationExecutionStatus : OpenStringEnum<XAmzTargetGetCalculationExecutionStatus>
{
    private XAmzTargetGetCalculationExecutionStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCalculationExecutionStatus AmazonAthenaGetCalculationExecutionStatus = new(
        "AmazonAthena.GetCalculationExecutionStatus");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetCalculationExecutionStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetCalculationExecutionStatus => onAmazonAthenaGetCalculationExecutionStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetCalculationExecutionStatus, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetCalculationExecutionStatus) onAmazonAthenaGetCalculationExecutionStatus();
        else otherwise(Value);
    }
}
