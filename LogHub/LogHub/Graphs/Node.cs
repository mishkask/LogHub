namespace LogHub.Graphs;

/// <summary>Сервис. Рёбра ведут к тем, от кого он зависит.</summary>
public sealed class Node(string name)
{
    private readonly List<Node> _dependencies = [];

    public string Name { get; } = name;

    public IReadOnlyList<Node> Dependencies => _dependencies;

    public void DependsOn(params Node[] others) => _dependencies.AddRange(others);

    public override string ToString() => Name;
}
