using LogHub.Configuration;
using LogHub.Filtering;

namespace LogHub.Composition.Filters;

public sealed class DuplicateFilterFactory : IFilterFactory
{
    public string Name => "duplicates";

    public FilterHandler Create(IConfigService config) => new DuplicateFilter();
}
