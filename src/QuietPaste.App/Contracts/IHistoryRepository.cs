using QuietPaste.App.Models;

namespace QuietPaste.App.Contracts;

public interface IHistoryRepository
{
    Task<IReadOnlyList<ClipboardItem>> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(IEnumerable<ClipboardItem> items, CancellationToken cancellationToken = default);
}
