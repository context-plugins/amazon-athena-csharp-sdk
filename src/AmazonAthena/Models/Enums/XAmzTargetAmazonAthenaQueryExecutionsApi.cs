using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaQueryExecutionsApi>))]
public sealed class XAmzTargetAmazonAthenaQueryExecutionsApi : OpenStringEnum<XAmzTargetAmazonAthenaQueryExecutionsApi>
{
    private XAmzTargetAmazonAthenaQueryExecutionsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaQueryExecutionsApi AmazonAthenaBatchGetQueryExecution = new(
        "AmazonAthena.BatchGetQueryExecution");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaBatchGetQueryExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaBatchGetQueryExecution => onAmazonAthenaBatchGetQueryExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaBatchGetQueryExecution, Action<string> otherwise)
    {
        if (this == AmazonAthenaBatchGetQueryExecution) onAmazonAthenaBatchGetQueryExecution();
        else otherwise(Value);
    }
}
