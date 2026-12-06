using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaNotebookApi>))]
public sealed class XAmzTargetAmazonAthenaNotebookApi : OpenStringEnum<XAmzTargetAmazonAthenaNotebookApi>
{
    private XAmzTargetAmazonAthenaNotebookApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaNotebookApi AmazonAthenaCreateNotebook = new(
        "AmazonAthena.CreateNotebook");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaCreateNotebook, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaCreateNotebook => onAmazonAthenaCreateNotebook(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaCreateNotebook, Action<string> otherwise)
    {
        if (this == AmazonAthenaCreateNotebook) onAmazonAthenaCreateNotebook();
        else otherwise(Value);
    }
}
