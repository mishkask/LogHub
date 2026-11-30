using System.Text.Encodings.Web;
using System.Text.Json;
using LogHub.Core;

namespace LogHub.Formatting;

/// <summary>
/// Одна запись — одна строка корректного JSON. Нужен для многострочных записей:
/// прежний формат json не экранирует переводы строк и обратные слеши.
/// </summary>
public sealed class JsonLinesFormatter : ILogFormatter
{
    private static readonly JsonSerializerOptions Options =
        new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public string Format(LogRecord record) => JsonSerializer.Serialize(
        new { date = record.Date, level = record.Severity, message = record.Message }, Options);
}
