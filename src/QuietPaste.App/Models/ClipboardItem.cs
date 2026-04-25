namespace QuietPaste.App.Models;

public sealed class ClipboardItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Content { get; set; } = string.Empty;

    public ClipboardContentType ContentType { get; set; } = ClipboardContentType.PlainText;

    public List<string> Tags { get; set; } = [];

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

    public bool IsPinned { get; set; }
}
