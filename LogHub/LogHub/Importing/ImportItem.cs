using LogHub.Core;

namespace LogHub.Importing;

/// <summary>Результат импорта одной записи. Record равен null, если запись отвергнута.</summary>
public sealed record ImportItem(string Raw, LogRecord? Record);
