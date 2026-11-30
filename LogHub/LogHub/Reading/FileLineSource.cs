namespace LogHub.Reading;

public sealed class FileLineSource(InputOptions input) : ILineSource
{
    public IEnumerable<string> ReadLines() => File.ReadLines(input.Path);
}
