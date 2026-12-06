using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePresignedNotebookUrl>))]
public sealed class XAmzTargetCreatePresignedNotebookUrl : OpenStringEnum<XAmzTargetCreatePresignedNotebookUrl>
{
    private XAmzTargetCreatePresignedNotebookUrl(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePresignedNotebookUrl AmazonAthenaCreatePresignedNotebookUrl = new(
        "AmazonAthena.CreatePresignedNotebookUrl");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaCreatePresignedNotebookUrl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaCreatePresignedNotebookUrl => onAmazonAthenaCreatePresignedNotebookUrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaCreatePresignedNotebookUrl, Action<string> otherwise)
    {
        if (this == AmazonAthenaCreatePresignedNotebookUrl) onAmazonAthenaCreatePresignedNotebookUrl();
        else otherwise(Value);
    }
}
