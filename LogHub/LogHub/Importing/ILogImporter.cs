namespace LogHub.Importing;

/// <summary>Стратегия: целиком заменяемый способ получить записи.</summary>
public interface ILogImporter
{
    IEnumerable<ImportItem> Import();
}
