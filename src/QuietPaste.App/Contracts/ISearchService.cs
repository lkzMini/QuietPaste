using QuietPaste.App.Models;

namespace QuietPaste.App.Contracts;

public interface ISearchService
{
    IReadOnlyList<ClipboardItem> Search(IEnumerable<ClipboardItem> items, string query, HistoryFilter filter);
}
