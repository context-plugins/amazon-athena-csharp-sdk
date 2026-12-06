using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListNotebookSessions>))]
public sealed class XAmzTargetListNotebookSessions : OpenStringEnum<XAmzTargetListNotebookSessions>
{
    private XAmzTargetListNotebookSessions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListNotebookSessions AmazonAthenaListNotebookSessions = new(
        "AmazonAthena.ListNotebookSessions");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListNotebookSessions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListNotebookSessions => onAmazonAthenaListNotebookSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListNotebookSessions, Action<string> otherwise)
    {
        if (this == AmazonAthenaListNotebookSessions) onAmazonAthenaListNotebookSessions();
        else otherwise(Value);
    }
}
