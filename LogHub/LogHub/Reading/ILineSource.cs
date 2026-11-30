namespace LogHub.Reading;

public interface ILineSource
{
    IEnumerable<string> ReadLines();
}
