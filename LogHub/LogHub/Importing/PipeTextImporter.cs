using LogHub.Core;
using LogHub.Parsing;

namespace LogHub.Importing;

/// <summary>Текстовый файл: одна строка «дата|уровень|сообщение» на запись.</summary>
public sealed class PipeTextImporter(Func<TextReader> openReader) : TextImporterBase(openReader)
{
    protected override IEnumerable<string> Read() => ReadLines();

    protected override LogRecord? Parse(string raw) => PipeLogParser.Parse(raw);
}
