using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The system table configuration. Always ALL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TableNameVariantSocfvb>))]
public sealed class TableNameVariantSocfvb : OpenStringEnum<TableNameVariantSocfvb>
{
    private TableNameVariantSocfvb(string value) : base(value)
    {
    }

    public static readonly TableNameVariantSocfvb All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action<string> otherwise)
    {
        if (this == All) onAll();
        else otherwise(Value);
    }
}
