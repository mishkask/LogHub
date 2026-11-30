namespace LogHub.Graphs;

/// <summary>Граф зависимостей сервисов LogHub с намеренно добавленным циклом.</summary>
public static class ServiceGraphDemo
{
    public static (DependencyGraph Graph, Node Root) Build()
    {
        var graph = new DependencyGraph();
        var api = graph.Add("Api");
        var importer = graph.Add("Importer");
        var processor = graph.Add("Processor");
        var config = graph.Add("Config");
        var sink = graph.Add("Sink");
        var alerts = graph.Add("Alerts");
        var notifier = graph.Add("Notifier");

        api.DependsOn(importer, processor);
        importer.DependsOn(config);
        processor.DependsOn(config, sink);
        sink.DependsOn(alerts);
        alerts.DependsOn(notifier);
        notifier.DependsOn(sink);
        return (graph, api);
    }

    public static void Print(TextWriter output)
    {
        var (graph, root) = Build();
        output.WriteLine("В глубину: " + string.Join(", ", DependencyGraph.DepthFirst(root)));
        output.WriteLine("В ширину:  " + string.Join(", ", DependencyGraph.BreadthFirst(root)));

        var cycle = graph.FindCycle();
        output.WriteLine(cycle is null ? "Циклов нет" : "Цикл: " + string.Join(" -> ", cycle));
    }
}
