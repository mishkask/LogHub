namespace LogHub.Core;

/// <summary>Порядок уровней важности. Меняется, только когда меняется набор уровней.</summary>
public static class SeverityScale
{
    private static readonly Dictionary<string, int> Ranks = new(StringComparer.Ordinal)
    {
        ["Debug"] = 0,
        ["Info"] = 1,
        ["Warning"] = 2,
        ["Error"] = 3,
        ["Critical"] = 4,
    };

    // Неизвестный уровень считается равным Info.
    public static int Rank(string severity) => Ranks.GetValueOrDefault(severity, Ranks["Info"]);
}
