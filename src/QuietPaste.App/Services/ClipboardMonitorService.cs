using QuietPaste.App.Contracts;
using Windows.ApplicationModel.DataTransfer;

namespace QuietPaste.App.Services;

public sealed class ClipboardMonitorService : IClipboardMonitorService
{
    private bool _isRunning;
    private string? _lastContent;

    public event EventHandler<string>? TextCopied;

    public void Start()
    {
        if (_isRunning)
        {
            return;
        }

        Clipboard.ContentChanged += OnClipboardContentChanged;
        _isRunning = true;
    }

    public void Stop()
    {
        if (!_isRunning)
        {
            return;
        }

        Clipboard.ContentChanged -= OnClipboardContentChanged;
        _isRunning = false;
    }

    public void Dispose() => Stop();

    private async void OnClipboardContentChanged(object? sender, object e)
    {
        try
        {
            var content = Clipboard.GetContent();
            if (!content.Contains(StandardDataFormats.Text))
            {
                return;
            }

            var text = (await content.GetTextAsync()).Trim();
            if (string.IsNullOrWhiteSpace(text) || string.Equals(text, _lastContent, StringComparison.Ordinal))
            {
                return;
            }

            _lastContent = text;
            TextCopied?.Invoke(this, text);
        }
        catch
        {
            // Clipboard access can be transiently locked by another app; the next change will be captured.
        }
    }
}
