using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// Specifies the type of data catalog to update. Specify LAMBDA for a federated catalog, HIVE for an external hive metastore, or GLUE for an Glue Data Catalog.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeUpdateDataCatalogInput>))]
public sealed class TypeUpdateDataCatalogInput : OpenStringEnum<TypeUpdateDataCatalogInput>
{
    private TypeUpdateDataCatalogInput(string value) : base(value)
    {
    }

    public static readonly TypeUpdateDataCatalogInput Lambda = new("LAMBDA");

    public static readonly TypeUpdateDataCatalogInput Glue = new("GLUE");

    public static readonly TypeUpdateDataCatalogInput Hive = new("HIVE");

    public static readonly TypeUpdateDataCatalogInput Federated = new("FEDERATED");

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
