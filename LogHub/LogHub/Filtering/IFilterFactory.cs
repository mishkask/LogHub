using LogHub.Configuration;

namespace LogHub.Filtering;

/// <summary>Фабрика звена. Новый фильтр — это новый класс-фабрика; остальной код не меняется.</summary>
public interface IFilterFactory
{
    string Name { get; }

    FilterHandler Create(IConfigService config);
}
