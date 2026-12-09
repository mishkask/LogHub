using LogHub.Configuration;
using LogHub.Filtering;

namespace LogHub.Composition.Filters;

public sealed class SeverityFilterFactory : IFilterFactory
{
    public string Name => "severity";

    public FilterHandler Create(IConfigService config) =>
        new MinSeverityFilter(new FilterOptions(config.GetValue("minSeverity")));
}
