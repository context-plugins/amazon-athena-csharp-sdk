using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Notebook;

/// <summary>
/// The inputs of the ExportNotebook operation.
/// </summary>
public sealed record ExportNotebookRequest
{
    public required XAmzTargetExportNotebook XAmzTarget { get; init; }
}
