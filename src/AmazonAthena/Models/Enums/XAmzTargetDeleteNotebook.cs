using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteNotebook>))]
public sealed class XAmzTargetDeleteNotebook : OpenStringEnum<XAmzTargetDeleteNotebook>
{
    private XAmzTargetDeleteNotebook(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteNotebook AmazonAthenaDeleteNotebook = new("AmazonAthena.DeleteNotebook");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaDeleteNotebook, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaDeleteNotebook => onAmazonAthenaDeleteNotebook(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaDeleteNotebook, Action<string> otherwise)
    {
        if (this == AmazonAthenaDeleteNotebook) onAmazonAthenaDeleteNotebook();
        else otherwise(Value);
    }
}
