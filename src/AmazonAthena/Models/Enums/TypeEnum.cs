using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The type of data catalog to create: LAMBDA for a federated catalog, GLUE for an Glue Data Catalog, and HIVE for an external Apache Hive metastore. FEDERATED is a federated catalog for which Athena creates the connection and the Lambda function for you based on the parameters that you pass. For FEDERATED type, we do not support IAM identity center.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Lambda = new("LAMBDA");

    public static readonly TypeEnum Glue = new("GLUE");

    public static readonly TypeEnum Hive = new("HIVE");

    public static readonly TypeEnum Federated = new("FEDERATED");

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
