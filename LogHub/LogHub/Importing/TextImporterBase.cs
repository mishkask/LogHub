namespace LogHub.Importing;

/// <summary>Общие шаги для источников, которые читаются из TextReader.</summary>
public abstract class TextImporterBase(Func<TextReader> openReader) : LogImporterBase
{
    private TextReader? _reader;

    protected sealed override void Open() => _reader = openReader();

    protected IEnumerable<string> ReadLines()
    {
        while (_reader!.ReadLine() is { } line)
        {
            yield return line;
        }
    }

    protected sealed override void Close() => _reader?.Close();

    protected sealed override void Release()
    {
        _reader?.Dispose();
        _reader = null;
    }
}
