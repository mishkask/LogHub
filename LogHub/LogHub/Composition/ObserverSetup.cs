using LogHub.Events;

namespace LogHub.Composition;

/// <summary>Подписывает на события конвейера тех, кого назвали в настройке «observers».</summary>
public static class ObserverSetup
{
    public static PipelineEvents Create(string names, TextWriter output, TextWriter alerts)
    {
        var events = new PipelineEvents();

        foreach (var name in names.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            _ = name switch
            {
                "counter" => events.Subscribe(new CountingObserver()),
                "alert" => events.Subscribe(new CriticalAlertObserver(alerts)),
                "console" => events.Subscribe(new ConsoleWriterObserver(output)),
                "statistics" => events.Subscribe(new StatisticsObserver()),
                _ => throw new NotSupportedException($"Подписчик '{name}' не поддерживается"),
            };
        }

        return events;
    }
}
