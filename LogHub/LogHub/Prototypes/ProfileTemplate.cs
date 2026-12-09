namespace LogHub.Prototypes;

public interface IPrototype<out T>
{
    /// <summary>Независимая копия: изменение копии не затрагивает оригинал.</summary>
    T Clone();
}

/// <summary>Настройки приёмника внутри шаблона: вложенный изменяемый объект.</summary>
public sealed class SinkSettings(string name, IDictionary<string, string> options) : IPrototype<SinkSettings>
{
    public string Name { get; set; } = name;

    public Dictionary<string, string> Options { get; } = new(options);

    public SinkSettings Clone() => new(Name, Options);
}

/// <summary>Шаблон профиля: клонируется и донастраивается.</summary>
public sealed class ProfileTemplate(string name, SinkSettings sink, IEnumerable<string> filters)
    : IPrototype<ProfileTemplate>
{
    public string Name { get; set; } = name;

    public SinkSettings Sink { get; private set; } = sink;

    public List<string> Filters { get; private set; } = [.. filters];

    /// <summary>
    /// Поверхностная копия: Sink и Filters у копии и оригинала — одни и те же объекты.
    /// Нужна как пример ловушки; для работы используйте Clone.
    /// </summary>
    public ProfileTemplate ShallowCopy() => (ProfileTemplate)MemberwiseClone();

    /// <summary>Глубокая копия: вложенные объекты копируются тоже.</summary>
    public ProfileTemplate Clone() => new(Name, Sink.Clone(), Filters);

    public IReadOnlyDictionary<string, string> ToSettings()
    {
        var settings = new Dictionary<string, string>(Sink.Options) { ["sink"] = Sink.Name };

        if (Filters.Count > 0)
        {
            settings["filters"] = string.Join(',', Filters);
        }

        return settings;
    }
}

/// <summary>Реестр базовых профилей. Выдаёт только копии, поэтому образец испортить нельзя.</summary>
public sealed class ProfileTemplates
{
    private readonly Dictionary<string, ProfileTemplate> _templates = new(StringComparer.Ordinal);

    public ProfileTemplates Register(ProfileTemplate template)
    {
        _templates[template.Name] = template.Clone();
        return this;
    }

    public ProfileTemplate Create(string name) => _templates.TryGetValue(name, out var template)
        ? template.Clone()
        : throw new KeyNotFoundException($"Шаблон профиля '{name}' не найден");

    public static ProfileTemplates Standard() => new ProfileTemplates()
        .Register(new ProfileTemplate("console",
            new SinkSettings("console", new Dictionary<string, string> { ["format"] = "plain", ["minSeverity"] = "Info" }),
            ["severity"]))
        .Register(new ProfileTemplate("file",
            new SinkSettings("file", new Dictionary<string, string> { ["format"] = "jsonl", ["minSeverity"] = "Warning" }),
            ["severity", "duplicates"]));
}
