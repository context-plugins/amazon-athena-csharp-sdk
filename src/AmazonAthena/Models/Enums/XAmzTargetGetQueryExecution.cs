using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetQueryExecution>))]
public sealed class XAmzTargetGetQueryExecution : OpenStringEnum<XAmzTargetGetQueryExecution>
{
    private XAmzTargetGetQueryExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetQueryExecution AmazonAthenaGetQueryExecution = new(
        "AmazonAthena.GetQueryExecution");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetQueryExecution, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetQueryExecution => onAmazonAthenaGetQueryExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetQueryExecution, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetQueryExecution) onAmazonAthenaGetQueryExecution();
        else otherwise(Value);
    }
}
