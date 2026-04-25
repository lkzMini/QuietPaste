namespace QuietPaste.App.Contracts;

public interface IClipboardMonitorService : IDisposable
{
    event EventHandler<string>? TextCopied;

    void Start();

    void Stop();
}
