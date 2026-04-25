using QuietPaste.App.Contracts;
using QuietPaste.App.Models;

namespace QuietPaste.App.Services;

public sealed class SearchService : ISearchService
{
    public IReadOnlyList<ClipboardItem> Search(IEnumerable<ClipboardItem> items, string query, HistoryFilter filter)
    {
        var normalizedQuery = query.Trim();

        return items
            .Where(item => MatchesFilter(item, filter))
            .Where(item => MatchesQuery(item, normalizedQuery))
            .OrderByDescending(item => item.IsPinned)
            .ThenByDescending(item => item.CreatedAt)
            .ToList();
    }

    private static bool MatchesFilter(ClipboardItem item, HistoryFilter filter)
        => filter switch
        {
            HistoryFilter.All => true,
            HistoryFilter.Links => item.ContentType == ClipboardContentType.Link || HasTag(item, "link"),
            HistoryFilter.Text => item.ContentType is ClipboardContentType.PlainText or ClipboardContentType.LongText,
            HistoryFilter.Code => item.ContentType == ClipboardContentType.Code || HasTag(item, "code"),
            HistoryFilter.Paths => item.ContentType == ClipboardContentType.WindowsPath || HasTag(item, "path"),
            HistoryFilter.Favorites => item.IsPinned,
            _ => true
        };

    private static bool HasTag(ClipboardItem item, string tag)
        => (item.Tags ?? [])
            .Any(existingTag => string.Equals(existingTag, tag, StringComparison.OrdinalIgnoreCase));

    private static bool MatchesQuery(ClipboardItem item, string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return true;
        }

        var content = item.Content ?? string.Empty;
        var tags = item.Tags ?? [];

        return content.Contains(query, StringComparison.OrdinalIgnoreCase) ||
               tags.Any(tag => !string.IsNullOrWhiteSpace(tag) && tag.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
               GetContentTypeText(item.ContentType).Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    private static string GetContentTypeText(ClipboardContentType contentType)
        => contentType switch
        {
            ClipboardContentType.PlainText => "text plain text",
            ClipboardContentType.Link => "link url website",
            ClipboardContentType.Email => "email",
            ClipboardContentType.Phone => "phone",
            ClipboardContentType.WindowsPath => "path windows file",
            ClipboardContentType.Code => "code snippet",
            ClipboardContentType.LongText => "long text",
            _ => contentType.ToString()
        };
}
