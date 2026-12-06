using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The type of notebook. Currently, the only valid type is IPYNB.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonAthenaNotebookApi>))]
public sealed class TypeAmazonAthenaNotebookApi : OpenStringEnum<TypeAmazonAthenaNotebookApi>
{
    private TypeAmazonAthenaNotebookApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonAthenaNotebookApi Ipynb = new("IPYNB");

    public TResult Match<TResult>(Func<TResult> onIpynb, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipynb => onIpynb(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpynb, Action<string> otherwise)
    {
        if (this == Ipynb) onIpynb();
        else otherwise(Value);
    }
}
