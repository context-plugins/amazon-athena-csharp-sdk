using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaNamedQueriesApi>))]
public sealed class XAmzTargetAmazonAthenaNamedQueriesApi : OpenStringEnum<XAmzTargetAmazonAthenaNamedQueriesApi>
{
    private XAmzTargetAmazonAthenaNamedQueriesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaNamedQueriesApi AmazonAthenaBatchGetNamedQuery = new(
        "AmazonAthena.BatchGetNamedQuery");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaBatchGetNamedQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaBatchGetNamedQuery => onAmazonAthenaBatchGetNamedQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaBatchGetNamedQuery, Action<string> otherwise)
    {
        if (this == AmazonAthenaBatchGetNamedQuery) onAmazonAthenaBatchGetNamedQuery();
        else otherwise(Value);
    }
}
