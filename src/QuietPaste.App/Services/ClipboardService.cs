using QuietPaste.App.Contracts;
using Windows.ApplicationModel.DataTransfer;

namespace QuietPaste.App.Services;

public sealed class ClipboardService : IClipboardService
{
    public Task CopyTextAsync(string text)
    {
        var package = new DataPackage();
        package.SetText(text);
        Clipboard.SetContent(package);
        Clipboard.Flush();

        return Task.CompletedTask;
    }
}
