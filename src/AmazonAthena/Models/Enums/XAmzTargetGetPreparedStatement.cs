using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPreparedStatement>))]
public sealed class XAmzTargetGetPreparedStatement : OpenStringEnum<XAmzTargetGetPreparedStatement>
{
    private XAmzTargetGetPreparedStatement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPreparedStatement AmazonAthenaGetPreparedStatement = new(
        "AmazonAthena.GetPreparedStatement");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetPreparedStatement, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetPreparedStatement => onAmazonAthenaGetPreparedStatement(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetPreparedStatement, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetPreparedStatement) onAmazonAthenaGetPreparedStatement();
        else otherwise(Value);
    }
}
