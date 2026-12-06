using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The type of data catalog to create: LAMBDA for a federated catalog, GLUE for an Glue Data Catalog, and HIVE for an external Apache Hive metastore. FEDERATED is a federated catalog for which Athena creates the connection and the Lambda function for you based on the parameters that you pass.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDataCatalog>))]
public sealed class TypeDataCatalog : OpenStringEnum<TypeDataCatalog>
{
    private TypeDataCatalog(string value) : base(value)
    {
    }

    public static readonly TypeDataCatalog Lambda = new("LAMBDA");

    public static readonly TypeDataCatalog Glue = new("GLUE");

    public static readonly TypeDataCatalog Hive = new("HIVE");

    public static readonly TypeDataCatalog Federated = new("FEDERATED");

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
