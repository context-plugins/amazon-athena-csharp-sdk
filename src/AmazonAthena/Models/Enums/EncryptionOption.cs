using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// Indicates whether Amazon S3 server-side encryption with Amazon S3-managed keys (SSE_S3), server-side encryption with KMS-managed keys (SSE_KMS), or client-side encryption with KMS-managed keys (CSE_KMS) is used. If a query runs in a workgroup and the workgroup overrides client-side settings, then the workgroup's setting for encryption is used. It specifies whether query results must be encrypted, for all queries that run in this workgroup.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionOption>))]
public sealed class EncryptionOption : OpenStringEnum<EncryptionOption>
{
    private EncryptionOption(string value) : base(value)
    {
    }

    public static readonly EncryptionOption SseS3 = new("SSE_S3");

    public static readonly EncryptionOption SseKms = new("SSE_KMS");

    public static readonly EncryptionOption CseKms = new("CSE_KMS");

    public TResult Match<TResult>(Func<TResult> onSseS3,
        Func<TResult> onSseKms,
        Func<TResult> onCseKms,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SseS3 => onSseS3(),
            _ when this == SseKms => onSseKms(),
            _ when this == CseKms => onCseKms(),
            _ => otherwise(Value)
        };

    public void Match(Action onSseS3, Action onSseKms, Action onCseKms, Action<string> otherwise)
    {
        if (this == SseS3) onSseS3();
        else if (this == SseKms) onSseKms();
        else if (this == CseKms) onCseKms();
        else otherwise(Value);
    }
}
