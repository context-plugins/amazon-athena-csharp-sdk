using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The type of query statement that was run. DDL indicates DDL query statements. DML indicates DML (Data Manipulation Language) query statements, such as CREATE TABLE AS SELECT. UTILITY indicates query statements other than DDL and DML, such as SHOW CREATE TABLE, EXPLAIN, DESCRIBE, or SHOW TABLES.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatementType>))]
public sealed class StatementType : OpenStringEnum<StatementType>
{
    private StatementType(string value) : base(value)
    {
    }

    public static readonly StatementType Ddl = new("DDL");

    public static readonly StatementType Dml = new("DML");

    public static readonly StatementType Utility = new("UTILITY");

    public TResult Match<TResult>(Func<TResult> onDdl,
        Func<TResult> onDml,
        Func<TResult> onUtility,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ddl => onDdl(),
            _ when this == Dml => onDml(),
            _ when this == Utility => onUtility(),
            _ => otherwise(Value)
        };

    public void Match(Action onDdl, Action onDml, Action onUtility, Action<string> otherwise)
    {
        if (this == Ddl) onDdl();
        else if (this == Dml) onDml();
        else if (this == Utility) onUtility();
        else otherwise(Value);
    }
}
