using QuietPaste.App.Models;

namespace QuietPaste.App.Contracts;

public interface ITaggingService
{
    ClipboardItem Classify(string content);
}
