namespace LogHub.Core;

public sealed record LogRecord(DateTime Date, string Severity, string Message);
