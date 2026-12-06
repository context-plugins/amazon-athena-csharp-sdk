using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeletePreparedStatement>))]
public sealed class XAmzTargetDeletePreparedStatement : OpenStringEnum<XAmzTargetDeletePreparedStatement>
{
    private XAmzTargetDeletePreparedStatement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeletePreparedStatement AmazonAthenaDeletePreparedStatement = new(
        "AmazonAthena.DeletePreparedStatement");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaDeletePreparedStatement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaDeletePreparedStatement => onAmazonAthenaDeletePreparedStatement(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaDeletePreparedStatement, Action<string> otherwise)
    {
        if (this == AmazonAthenaDeletePreparedStatement) onAmazonAthenaDeletePreparedStatement();
        else otherwise(Value);
    }
}
