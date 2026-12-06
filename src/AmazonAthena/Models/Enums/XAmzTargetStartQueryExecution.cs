using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartQueryExecution>))]
public sealed class XAmzTargetStartQueryExecution : OpenStringEnum<XAmzTargetStartQueryExecution>
{
    private XAmzTargetStartQueryExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartQueryExecution AmazonAthenaStartQueryExecution = new(
        "AmazonAthena.StartQueryExecution");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaStartQueryExecution, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaStartQueryExecution => onAmazonAthenaStartQueryExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaStartQueryExecution, Action<string> otherwise)
    {
        if (this == AmazonAthenaStartQueryExecution) onAmazonAthenaStartQueryExecution();
        else otherwise(Value);
    }
}
