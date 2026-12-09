using LogHub.Core;

namespace LogHub.Importing;

/// <summary>Шаблонный метод: порядок шагов задан здесь, сами шаги — в наследниках.</summary>
public abstract class LogImporterBase : ILogImporter
{
    // Метод невиртуальный: наследник не может поменять порядок шагов.
    public IEnumerable<ImportItem> Import()
    {
        Open();
        try
        {
            foreach (var raw in Read())
            {
                var record = Parse(raw);
                yield return new ImportItem(raw, record is not null && Validate(record) ? record : null);
            }
        }
        finally
        {
            try
            {
                Close();
            }
            finally
            {
                Release();
            }
        }
    }

    protected virtual void Open()
    {
    }

    /// <summary>Делит источник на сырые записи.</summary>
    protected abstract IEnumerable<string> Read();

    /// <returns>null, если сырая запись не соответствует формату.</returns>
    protected abstract LogRecord? Parse(string raw);

    /// <summary>Хук. По умолчанию принимает любую разобранную запись.</summary>
    protected virtual bool Validate(LogRecord record) => true;

    protected virtual void Close()
    {
    }

    protected virtual void Release()
    {
    }
}
