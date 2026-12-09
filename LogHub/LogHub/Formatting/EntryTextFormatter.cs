using LogHub.Core;
using LogHub.Entries;

namespace LogHub.Formatting;

/// <summary>Формат «entries»: вид записи определяется и форматируется посетителем.</summary>
public sealed class EntryTextFormatter : ILogFormatter
{
    public string Format(LogRecord record)
    {
        var visitor = new TextFormatVisitor();
        LogEntryClassifier.Classify(record).Accept(visitor);
        return visitor.Text;
    }
}
