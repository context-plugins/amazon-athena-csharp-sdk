using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaPreparedStatementsApi>))]
public sealed class XAmzTargetAmazonAthenaPreparedStatementsApi : OpenStringEnum<XAmzTargetAmazonAthenaPreparedStatementsApi>
{
    private XAmzTargetAmazonAthenaPreparedStatementsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaPreparedStatementsApi AmazonAthenaBatchGetPreparedStatement = new(
        "AmazonAthena.BatchGetPreparedStatement");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaBatchGetPreparedStatement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaBatchGetPreparedStatement => onAmazonAthenaBatchGetPreparedStatement(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaBatchGetPreparedStatement, Action<string> otherwise)
    {
        if (this == AmazonAthenaBatchGetPreparedStatement) onAmazonAthenaBatchGetPreparedStatement();
        else otherwise(Value);
    }
}
