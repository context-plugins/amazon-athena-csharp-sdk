using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListQueryExecutions>))]
public sealed class XAmzTargetListQueryExecutions : OpenStringEnum<XAmzTargetListQueryExecutions>
{
    private XAmzTargetListQueryExecutions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListQueryExecutions AmazonAthenaListQueryExecutions = new(
        "AmazonAthena.ListQueryExecutions");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListQueryExecutions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListQueryExecutions => onAmazonAthenaListQueryExecutions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListQueryExecutions, Action<string> otherwise)
    {
        if (this == AmazonAthenaListQueryExecutions) onAmazonAthenaListQueryExecutions();
        else otherwise(Value);
    }
}
