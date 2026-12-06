using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePreparedStatement>))]
public sealed class XAmzTargetCreatePreparedStatement : OpenStringEnum<XAmzTargetCreatePreparedStatement>
{
    private XAmzTargetCreatePreparedStatement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePreparedStatement AmazonAthenaCreatePreparedStatement = new(
        "AmazonAthena.CreatePreparedStatement");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaCreatePreparedStatement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaCreatePreparedStatement => onAmazonAthenaCreatePreparedStatement(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaCreatePreparedStatement, Action<string> otherwise)
    {
        if (this == AmazonAthenaCreatePreparedStatement) onAmazonAthenaCreatePreparedStatement();
        else otherwise(Value);
    }
}
