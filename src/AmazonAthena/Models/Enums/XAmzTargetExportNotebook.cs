using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportNotebook>))]
public sealed class XAmzTargetExportNotebook : OpenStringEnum<XAmzTargetExportNotebook>
{
    private XAmzTargetExportNotebook(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportNotebook AmazonAthenaExportNotebook = new("AmazonAthena.ExportNotebook");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaExportNotebook, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaExportNotebook => onAmazonAthenaExportNotebook(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaExportNotebook, Action<string> otherwise)
    {
        if (this == AmazonAthenaExportNotebook) onAmazonAthenaExportNotebook();
        else otherwise(Value);
    }
}
