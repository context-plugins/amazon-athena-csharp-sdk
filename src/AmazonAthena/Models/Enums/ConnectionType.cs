using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The type of connection for a FEDERATED data catalog (for example, REDSHIFT, MYSQL, or SQLSERVER). For information about individual connectors, see Available data source connectors.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionType>))]
public sealed class ConnectionType : OpenStringEnum<ConnectionType>
{
    private ConnectionType(string value) : base(value)
    {
    }

    public static readonly ConnectionType Dynamodb = new("DYNAMODB");

    public static readonly ConnectionType Mysql = new("MYSQL");

    public static readonly ConnectionType Postgresql = new("POSTGRESQL");

    public static readonly ConnectionType Redshift = new("REDSHIFT");

    public static readonly ConnectionType Oracle = new("ORACLE");

    public static readonly ConnectionType Synapse = new("SYNAPSE");

    public static readonly ConnectionType Sqlserver = new("SQLSERVER");

    public static readonly ConnectionType Db2 = new("DB2");

    public static readonly ConnectionType Opensearch = new("OPENSEARCH");

    public static readonly ConnectionType Bigquery = new("BIGQUERY");

    public static readonly ConnectionType Googlecloudstorage = new("GOOGLECLOUDSTORAGE");

    public static readonly ConnectionType Hbase = new("HBASE");

    public static readonly ConnectionType Documentdb = new("DOCUMENTDB");

    public static readonly ConnectionType Cmdb = new("CMDB");

    public static readonly ConnectionType Tpcds = new("TPCDS");

    public static readonly ConnectionType Timestream = new("TIMESTREAM");

    public static readonly ConnectionType Saphana = new("SAPHANA");

    public static readonly ConnectionType Snowflake = new("SNOWFLAKE");

    public static readonly ConnectionType Datalakegen2 = new("DATALAKEGEN2");

    public static readonly ConnectionType Db2As400 = new("DB2AS400");

    public TResult Match<TResult>(Func<TResult> onDynamodb,
        Func<TResult> onMysql,
        Func<TResult> onPostgresql,
        Func<TResult> onRedshift,
        Func<TResult> onOracle,
        Func<TResult> onSynapse,
        Func<TResult> onSqlserver,
        Func<TResult> onDb2,
        Func<TResult> onOpensearch,
        Func<TResult> onBigquery,
        Func<TResult> onGooglecloudstorage,
        Func<TResult> onHbase,
        Func<TResult> onDocumentdb,
        Func<TResult> onCmdb,
        Func<TResult> onTpcds,
        Func<TResult> onTimestream,
        Func<TResult> onSaphana,
        Func<TResult> onSnowflake,
        Func<TResult> onDatalakegen2,
        Func<TResult> onDb2As400,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Dynamodb => onDynamodb(),
            _ when this == Mysql => onMysql(),
            _ when this == Postgresql => onPostgresql(),
            _ when this == Redshift => onRedshift(),
            _ when this == Oracle => onOracle(),
            _ when this == Synapse => onSynapse(),
            _ when this == Sqlserver => onSqlserver(),
            _ when this == Db2 => onDb2(),
            _ when this == Opensearch => onOpensearch(),
            _ when this == Bigquery => onBigquery(),
            _ when this == Googlecloudstorage => onGooglecloudstorage(),
            _ when this == Hbase => onHbase(),
            _ when this == Documentdb => onDocumentdb(),
            _ when this == Cmdb => onCmdb(),
            _ when this == Tpcds => onTpcds(),
            _ when this == Timestream => onTimestream(),
            _ when this == Saphana => onSaphana(),
            _ when this == Snowflake => onSnowflake(),
            _ when this == Datalakegen2 => onDatalakegen2(),
            _ when this == Db2As400 => onDb2As400(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamodb,
        Action onMysql,
        Action onPostgresql,
        Action onRedshift,
        Action onOracle,
        Action onSynapse,
        Action onSqlserver,
        Action onDb2,
        Action onOpensearch,
        Action onBigquery,
        Action onGooglecloudstorage,
        Action onHbase,
        Action onDocumentdb,
        Action onCmdb,
        Action onTpcds,
        Action onTimestream,
        Action onSaphana,
        Action onSnowflake,
        Action onDatalakegen2,
        Action onDb2As400,
        Action<string> otherwise)
    {
        if (this == Dynamodb) onDynamodb();
        else if (this == Mysql) onMysql();
        else if (this == Postgresql) onPostgresql();
        else if (this == Redshift) onRedshift();
        else if (this == Oracle) onOracle();
        else if (this == Synapse) onSynapse();
        else if (this == Sqlserver) onSqlserver();
        else if (this == Db2) onDb2();
        else if (this == Opensearch) onOpensearch();
        else if (this == Bigquery) onBigquery();
        else if (this == Googlecloudstorage) onGooglecloudstorage();
        else if (this == Hbase) onHbase();
        else if (this == Documentdb) onDocumentdb();
        else if (this == Cmdb) onCmdb();
        else if (this == Tpcds) onTpcds();
        else if (this == Timestream) onTimestream();
        else if (this == Saphana) onSaphana();
        else if (this == Snowflake) onSnowflake();
        else if (this == Datalakegen2) onDatalakegen2();
        else if (this == Db2As400) onDb2As400();
        else otherwise(Value);
    }
}
