using System.Text.Json;
using LogHub.Adapters.External;
using LogHub.Core;
using LogHub.Sinks;

namespace LogHub.Adapters;

/// <summary>Адаптер объекта: чужой приёмник хранится как поле (композиция).</summary>
public sealed class SqlSinkAdapter(ExternalSqlLog external) : ILogSink
{
    public void Write(LogRecord record, string text) =>
        external.Save(record.Date, SeverityScale.Rank(record.Severity), text);
}

/// <summary>Адаптер класса: наследует чужой класс и добавляет ILogSink. Чужой Save остаётся виден снаружи.</summary>
public sealed class SqlSinkClassAdapter : ExternalSqlLog, ILogSink
{
    public void Write(LogRecord record, string text) =>
        Save(record.Date, SeverityScale.Rank(record.Severity), text);
}

public sealed class DocumentSinkAdapter(ExternalDocumentStore external) : ILogSink
{
    public void Write(LogRecord record, string text)
    {
        using var document = DocumentFactory.From(record, text);
        external.Push(document);
    }
}

public sealed class DocumentSinkClassAdapter : ExternalDocumentStore, ILogSink
{
    public void Write(LogRecord record, string text)
    {
        using var document = DocumentFactory.From(record, text);
        Push(document);
    }
}

internal static class DocumentFactory
{
    public static JsonDocument From(LogRecord record, string text) => JsonSerializer.SerializeToDocument(
        new { date = record.Date, severity = record.Severity, message = text });
}
