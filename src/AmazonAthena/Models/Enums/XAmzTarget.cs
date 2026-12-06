using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AmazonAthenaGetCalculationExecution = new("AmazonAthena.GetCalculationExecution");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetCalculationExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetCalculationExecution => onAmazonAthenaGetCalculationExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetCalculationExecution, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetCalculationExecution) onAmazonAthenaGetCalculationExecution();
        else otherwise(Value);
    }
}
