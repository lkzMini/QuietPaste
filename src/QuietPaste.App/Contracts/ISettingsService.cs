using QuietPaste.App.Models;

namespace QuietPaste.App.Contracts;

public interface ISettingsService
{
    string AppDataFolder { get; }

    string HistoryFilePath { get; }

    string SettingsFilePath { get; }

    Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default);
}
