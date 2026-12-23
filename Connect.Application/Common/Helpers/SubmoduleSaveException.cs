namespace Connect.Application.Common.Models;

public sealed class SubmoduleSaveException(string message, bool missingRecord, Exception innerException)
    : Exception(message, innerException)
{
    public bool MissingRecord { get; } = missingRecord;
}
