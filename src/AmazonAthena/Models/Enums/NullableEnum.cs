using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// Unsupported constraint. This value always shows as UNKNOWN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NullableEnum>))]
public sealed class NullableEnum : OpenStringEnum<NullableEnum>
{
    private NullableEnum(string value) : base(value)
    {
    }

    public static readonly NullableEnum NotNull = new("NOT_NULL");

    public static readonly NullableEnum Nullable = new("NULLABLE");

    public static readonly NullableEnum Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onNotNull,
        Func<TResult> onNullable,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotNull => onNotNull(),
            _ when this == Nullable => onNullable(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotNull, Action onNullable, Action onUnknown, Action<string> otherwise)
    {
        if (this == NotNull) onNotNull();
        else if (this == Nullable) onNullable();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
