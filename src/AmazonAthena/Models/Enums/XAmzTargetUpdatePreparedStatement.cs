using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePreparedStatement>))]
public sealed class XAmzTargetUpdatePreparedStatement : OpenStringEnum<XAmzTargetUpdatePreparedStatement>
{
    private XAmzTargetUpdatePreparedStatement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePreparedStatement AmazonAthenaUpdatePreparedStatement = new(
        "AmazonAthena.UpdatePreparedStatement");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaUpdatePreparedStatement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaUpdatePreparedStatement => onAmazonAthenaUpdatePreparedStatement(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaUpdatePreparedStatement, Action<string> otherwise)
    {
        if (this == AmazonAthenaUpdatePreparedStatement) onAmazonAthenaUpdatePreparedStatement();
        else otherwise(Value);
    }
}
