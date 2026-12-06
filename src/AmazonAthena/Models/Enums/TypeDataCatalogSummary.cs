using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The data catalog type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDataCatalogSummary>))]
public sealed class TypeDataCatalogSummary : OpenStringEnum<TypeDataCatalogSummary>
{
    private TypeDataCatalogSummary(string value) : base(value)
    {
    }

    public static readonly TypeDataCatalogSummary Lambda = new("LAMBDA");

    public static readonly TypeDataCatalogSummary Glue = new("GLUE");

    public static readonly TypeDataCatalogSummary Hive = new("HIVE");

    public static readonly TypeDataCatalogSummary Federated = new("FEDERATED");

    public TResult Match<TResult>(Func<TResult> onLambda,
        Func<TResult> onGlue,
        Func<TResult> onHive,
        Func<TResult> onFederated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lambda => onLambda(),
            _ when this == Glue => onGlue(),
            _ when this == Hive => onHive(),
            _ when this == Federated => onFederated(),
            _ => otherwise(Value)
        };

    public void Match(Action onLambda, Action onGlue, Action onHive, Action onFederated, Action<string> otherwise)
    {
        if (this == Lambda) onLambda();
        else if (this == Glue) onGlue();
        else if (this == Hive) onHive();
        else if (this == Federated) onFederated();
        else otherwise(Value);
    }
}
