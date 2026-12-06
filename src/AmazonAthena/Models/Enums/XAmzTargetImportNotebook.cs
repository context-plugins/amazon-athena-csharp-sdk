using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetImportNotebook>))]
public sealed class XAmzTargetImportNotebook : OpenStringEnum<XAmzTargetImportNotebook>
{
    private XAmzTargetImportNotebook(string value) : base(value)
    {
    }

    public static readonly XAmzTargetImportNotebook AmazonAthenaImportNotebook = new("AmazonAthena.ImportNotebook");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaImportNotebook, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaImportNotebook => onAmazonAthenaImportNotebook(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaImportNotebook, Action<string> otherwise)
    {
        if (this == AmazonAthenaImportNotebook) onAmazonAthenaImportNotebook();
        else otherwise(Value);
    }
}
