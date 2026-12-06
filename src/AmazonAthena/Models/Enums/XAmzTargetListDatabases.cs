using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDatabases>))]
public sealed class XAmzTargetListDatabases : OpenStringEnum<XAmzTargetListDatabases>
{
    private XAmzTargetListDatabases(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDatabases AmazonAthenaListDatabases = new("AmazonAthena.ListDatabases");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListDatabases, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListDatabases => onAmazonAthenaListDatabases(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListDatabases, Action<string> otherwise)
    {
        if (this == AmazonAthenaListDatabases) onAmazonAthenaListDatabases();
        else otherwise(Value);
    }
}
