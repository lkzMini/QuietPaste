using System.Text.Json;
using QuietPaste.App.Contracts;
using QuietPaste.App.Models;

namespace QuietPaste.App.Repositories;

public sealed class HistoryRepository : IHistoryRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly ISettingsService _settings;

    public HistoryRepository(ISettingsService settings)
    {
        _settings = settings;
    }

    public async Task<IReadOnlyList<ClipboardItem>> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_settings.HistoryFilePath))
        {
            return [];
        }

        try
        {
            await using var stream = File.OpenRead(_settings.HistoryFilePath);
            var items = await JsonSerializer.DeserializeAsync<List<ClipboardItem>>(stream, SerializerOptions, cancellationToken);
            return NormalizeItems(items);
        }
        catch (JsonException)
        {
            return [];
        }
        catch (IOException)
        {
            return [];
        }
    }

    public async Task SaveAsync(IEnumerable<ClipboardItem> items, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_settings.AppDataFolder);

        var temporaryPath = $"{_settings.HistoryFilePath}.tmp";
        var snapshot = items.ToList();

        await using (var stream = File.Create(temporaryPath))
        {
            await JsonSerializer.SerializeAsync(stream, NormalizeItems(snapshot), SerializerOptions, cancellationToken);
        }

        File.Move(temporaryPath, _settings.HistoryFilePath, overwrite: true);
    }

    private static IReadOnlyList<ClipboardItem> NormalizeItems(IEnumerable<ClipboardItem>? items)
        => (items ?? [])
            .Where(item => item is not null)
            .Select(NormalizeItem)
            .Where(item => !string.IsNullOrWhiteSpace(item.Content))
            .OrderByDescending(item => item.IsPinned)
            .ThenByDescending(item => item.CreatedAt)
            .ToList();

    private static ClipboardItem NormalizeItem(ClipboardItem item)
    {
        var normalizedContent = (item.Content ?? string.Empty).Trim();
        var normalizedTags = (item.Tags ?? [])
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .Select(tag => tag.Trim().ToLowerInvariant())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new ClipboardItem
        {
            Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id,
            Content = normalizedContent,
            ContentType = Enum.IsDefined(typeof(ClipboardContentType), item.ContentType)
                ? item.ContentType
                : ClipboardContentType.PlainText,
            Tags = normalizedTags,
            CreatedAt = item.CreatedAt == default ? DateTimeOffset.Now : item.CreatedAt,
            IsPinned = item.IsPinned
        };
    }
}
