namespace QuietPaste.App.Contracts;

public interface IClipboardService
{
    Task CopyTextAsync(string text);
}
