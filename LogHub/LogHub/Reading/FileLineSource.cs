namespace LogHub.Reading;

public sealed class FileLineSource(string path) : ILineSource
{
    public IEnumerable<string> ReadLines() => File.ReadLines(path);
}
