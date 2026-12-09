using System.Globalization;
using LogHub.Configuration;
using LogHub.Filtering;

namespace LogHub.Composition.Filters;

/// <summary>Фильтр «age»: срок в сутках берётся из настройки «maxAgeDays».</summary>
public sealed class AgeFilterFactory(TimeProvider clock) : IFilterFactory
{
    public string Name => "age";

    public FilterHandler Create(IConfigService config) =>
        new MaxAgeFilter(TimeSpan.FromDays(double.Parse(config.GetValue("maxAgeDays"), CultureInfo.InvariantCulture)), clock);
}
