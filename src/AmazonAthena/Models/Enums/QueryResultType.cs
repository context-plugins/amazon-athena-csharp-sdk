using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// When you set this to DATA_ROWS or empty, GetQueryResults returns the query results in rows. If set to DATA_MANIFEST, it returns the manifest file in rows. Only the query types CREATE TABLE AS SELECT, UNLOAD, and INSERT can generate a manifest file. If you use DATA_MANIFEST for other query types, the query will fail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryResultType>))]
public sealed class QueryResultType : OpenStringEnum<QueryResultType>
{
    private QueryResultType(string value) : base(value)
    {
    }

    public static readonly QueryResultType DataManifest = new("DATA_MANIFEST");

    public static readonly QueryResultType DataRows = new("DATA_ROWS");

    public TResult Match<TResult>(Func<TResult> onDataManifest,
        Func<TResult> onDataRows,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataManifest => onDataManifest(),
            _ when this == DataRows => onDataRows(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataManifest, Action onDataRows, Action<string> otherwise)
    {
        if (this == DataManifest) onDataManifest();
        else if (this == DataRows) onDataRows();
        else otherwise(Value);
    }
}
