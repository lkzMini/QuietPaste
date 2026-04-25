using QuietPaste.App.Helpers;
using QuietPaste.App.Models;

namespace QuietPaste.App.ViewModels;

public sealed class ClipboardItemViewModel : ViewModelBase
{
    private readonly ClipboardItem _item;
    private readonly Func<ClipboardItemViewModel, Task> _copyAgain;
    private readonly Func<ClipboardItemViewModel, Task> _togglePin;
    private readonly Func<ClipboardItemViewModel, Task> _delete;
    private int _copyFeedbackVersion;
    private bool _isCopyFeedbackVisible;

    public ClipboardItemViewModel(
        ClipboardItem item,
        Func<ClipboardItemViewModel, Task> copyAgain,
        Func<ClipboardItemViewModel, Task> togglePin,
        Func<ClipboardItemViewModel, Task> delete)
    {
        _item = item;
        _copyAgain = copyAgain;
        _togglePin = togglePin;
        _delete = delete;

        CopyAgainCommand = new AsyncRelayCommand(() => _copyAgain(this));
        TogglePinCommand = new AsyncRelayCommand(() => _togglePin(this));
        DeleteCommand = new AsyncRelayCommand(() => _delete(this));
    }

    public Guid Id => _item.Id;

    public ClipboardItem Model => _item;

    public string Preview => TextPreviewHelper.CreatePreview(Content);

    public string Content => _item.Content ?? string.Empty;

    public IReadOnlyList<string> Tags => _item.Tags ?? [];

    public string CreatedAtText => _item.CreatedAt.ToLocalTime().ToString("MMM d, h:mm tt");

    public string ContentTypeLabel
        => _item.ContentType switch
        {
            ClipboardContentType.PlainText => "Text",
            ClipboardContentType.Link => "Link",
            ClipboardContentType.Email => "Email",
            ClipboardContentType.Phone => "Phone",
            ClipboardContentType.WindowsPath => "Path",
            ClipboardContentType.Code => "Code",
            ClipboardContentType.LongText => "Long text",
            _ => "Text"
        };

    public string MetaText => $"{ContentTypeLabel} - {CreatedAtText}";

    public string DetailText => $"{Content.Length} character{(Content.Length == 1 ? string.Empty : "s")}";

    public bool IsCopyFeedbackVisible
    {
        get => _isCopyFeedbackVisible;
        private set => SetProperty(ref _isCopyFeedbackVisible, value);
    }

    public bool IsPinned
    {
        get => _item.IsPinned;
        set
        {
            if (_item.IsPinned == value)
            {
                return;
            }

            _item.IsPinned = value;
            OnPropertyChanged();
        }
    }

    public AsyncRelayCommand CopyAgainCommand { get; }

    public AsyncRelayCommand TogglePinCommand { get; }

    public AsyncRelayCommand DeleteCommand { get; }

    public async Task ShowCopiedFeedbackAsync()
    {
        var version = ++_copyFeedbackVersion;
        IsCopyFeedbackVisible = true;

        await Task.Delay(1400);

        if (_copyFeedbackVersion == version)
        {
            IsCopyFeedbackVisible = false;
        }
    }

    public void UpdateTags(IEnumerable<string> tags)
    {
        _item.Tags = tags.ToList();
        OnPropertyChanged(nameof(Tags));
    }

    public void UpdateCreatedAt(DateTimeOffset createdAt)
    {
        _item.CreatedAt = createdAt;
        OnPropertyChanged(nameof(CreatedAtText));
        OnPropertyChanged(nameof(MetaText));
    }
}
