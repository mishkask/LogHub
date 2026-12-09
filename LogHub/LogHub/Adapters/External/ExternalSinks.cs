using System.Text.Json;

namespace LogHub.Adapters.External;

public sealed record SqlRow(DateTime Date, int Severity, string Message);

/// <summary>«Чужой» приёмник в стиле SQL. Интерфейс несовместим с ILogSink и менять его нельзя.</summary>
public class ExternalSqlLog
{
    private readonly List<SqlRow> _rows = [];

    public IReadOnlyList<SqlRow> Rows => _rows;

    public void Save(DateTime date, int severity, string message) => _rows.Add(new SqlRow(date, severity, message));
}

/// <summary>«Чужой» документный приёмник: принимает JsonDocument.</summary>
public class ExternalDocumentStore
{
    private readonly List<string> _documents = [];

    public IReadOnlyList<string> Documents => _documents;

    public void Push(JsonDocument doc) => _documents.Add(doc.RootElement.GetRawText());
}
