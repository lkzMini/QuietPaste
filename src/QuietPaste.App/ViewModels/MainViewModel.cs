using System.Collections.ObjectModel;
using Microsoft.UI.Dispatching;
using QuietPaste.App.Contracts;
using QuietPaste.App.Helpers;
using QuietPaste.App.Models;
using QuietPaste.App.Repositories;
using QuietPaste.App.Services;
using QuietPaste.App.Settings;

namespace QuietPaste.App.ViewModels;

public sealed class MainViewModel : ViewModelBase, IDisposable
{
    private const int DefaultHistoryLimit = 250;
    private const int MinimumHistoryLimit = 25;
    private const int MaximumHistoryLimit = 1000;

    private readonly DispatcherQueue _dispatcherQueue;
    private readonly IClipboardMonitorService _clipboardMonitor;
    private readonly IClipboardService _clipboardService;
    private readonly ITaggingService _taggingService;
    private readonly ISearchService _searchService;
    private readonly IHistoryRepository _historyRepository;
    private readonly ISettingsService _settingsService;
    private readonly List<ClipboardItem> _allItems = [];

    private AppSettings _settings = new();
    private bool _isDisposed;
    private string _searchText = string.Empty;
    private string _historyLimitText = DefaultHistoryLimit.ToString();
    private string _editableTagsText = string.Empty;
    private HistoryFilter _selectedFilter = HistoryFilter.All;
    private Guid? _selectedItemId;
    private ClipboardItemViewModel? _selectedItem;
    private bool _isLoading = true;
    private string _statusText = "Loading history...";

    public MainViewModel(DispatcherQueue dispatcherQueue)
        : this(
            dispatcherQueue,
            new ClipboardMonitorService(),
            new ClipboardService(),
            new TaggingService(),
            new SearchService(),
            new SettingsService())
    {
    }

    public MainViewModel(
        DispatcherQueue dispatcherQueue,
        IClipboardMonitorService clipboardMonitor,
        IClipboardService clipboardService,
        ITaggingService taggingService,
        ISearchService searchService,
        ISettingsService settingsService)
        : this(
            dispatcherQueue,
            clipboardMonitor,
            clipboardService,
            taggingService,
            searchService,
            new HistoryRepository(settingsService),
            settingsService)
    {
    }

    public MainViewModel(
        DispatcherQueue dispatcherQueue,
        IClipboardMonitorService clipboardMonitor,
        IClipboardService clipboardService,
        ITaggingService taggingService,
        ISearchService searchService,
        IHistoryRepository historyRepository,
        ISettingsService settingsService)
    {
        _dispatcherQueue = dispatcherQueue;
        _clipboardMonitor = clipboardMonitor;
        _clipboardService = clipboardService;
        _taggingService = taggingService;
        _searchService = searchService;
        _settingsService = settingsService;
        _historyRepository = historyRepository;

        ClearHistoryCommand = new AsyncRelayCommand(ClearHistoryAsync, () => _allItems.Count > 0);
        SaveTagsCommand = new AsyncRelayCommand(SaveTagsAsync, () => SelectedItem is not null);

        Filters =
        [
            new("All", HistoryFilter.All, SelectFilter),
            new("Links", HistoryFilter.Links, SelectFilter),
            new("Text", HistoryFilter.Text, SelectFilter),
            new("Code", HistoryFilter.Code, SelectFilter),
            new("Paths", HistoryFilter.Paths, SelectFilter),
            new("Favorites", HistoryFilter.Favorites, SelectFilter)
        ];

        _ = InitializeAsync();
    }

    public ObservableCollection<ClipboardItemViewModel> Items { get; } = [];

    public ObservableCollection<FilterOptionViewModel> Filters { get; }

    public AsyncRelayCommand ClearHistoryCommand { get; }

    public AsyncRelayCommand SaveTagsCommand { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                RefreshVisibleItems();
            }
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
            {
                OnPropertyChanged(nameof(IsEmptyStateVisible));
            }
        }
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string EmptyStateText
        => string.IsNullOrWhiteSpace(SearchText) && _selectedFilter == HistoryFilter.All
            ? "Copy text anywhere in Windows. Your recent clips will appear here."
            : "No saved clips match this view.";

    public bool HasVisibleItems => Items.Count > 0;

    public bool IsEmptyStateVisible => !IsLoading && !HasVisibleItems;

    public ClipboardItemViewModel? SelectedItem
    {
        get => _selectedItem;
        set => SetSelectedItem(value, preserveEditorTextWhenSameItem: false);
    }

    public bool HasSelectedItem => SelectedItem is not null;

    public string EditableTagsText
    {
        get => _editableTagsText;
        set => SetProperty(ref _editableTagsText, value);
    }

    public string HistoryLimitText
    {
        get => _historyLimitText;
        set
        {
            if (!SetProperty(ref _historyLimitText, value))
            {
                return;
            }

            UpdateHistoryLimit(value);
        }
    }

    public bool ClearHistoryOnExit
    {
        get => _settings.ClearHistoryOnExit;
        set
        {
            if (_settings.ClearHistoryOnExit == value)
            {
                return;
            }

            _settings.ClearHistoryOnExit = value;
            OnPropertyChanged();
            _ = SaveSettingsAsync();
        }
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        _clipboardMonitor.TextCopied -= OnTextCopied;
        _clipboardMonitor.Dispose();

        if (_settings.ClearHistoryOnExit)
        {
            try
            {
                _historyRepository.SaveAsync([]).GetAwaiter().GetResult();
            }
            catch
            {
            }
        }
    }

    private async Task InitializeAsync()
    {
        var loadedWithFallback = false;

        try
        {
            _settings = await _settingsService.LoadAsync();
            _settings.HistoryLimit = NormalizeHistoryLimit(_settings.HistoryLimit);
            _historyLimitText = _settings.HistoryLimit.ToString();
            OnPropertyChanged(nameof(HistoryLimitText));
            OnPropertyChanged(nameof(ClearHistoryOnExit));

            var loadedItems = await _historyRepository.LoadAsync();
            _allItems.Clear();
            _allItems.AddRange(loadedItems);
            TrimHistoryToLimit();
        }
        catch
        {
            loadedWithFallback = true;
            _allItems.Clear();
        }
        finally
        {
            IsLoading = false;
            SelectFilter(HistoryFilter.All);
        }

        if (_isDisposed)
        {
            return;
        }

        _clipboardMonitor.TextCopied += OnTextCopied;
        _clipboardMonitor.Start();

        StatusText = loadedWithFallback
            ? "Monitoring clipboard - started with empty history"
            : "Monitoring clipboard";
    }

    private void SelectFilter(HistoryFilter filter)
    {
        _selectedFilter = filter;

        foreach (var option in Filters)
        {
            option.IsSelected = option.Filter == filter;
        }

        RefreshVisibleItems();
    }

    private ClipboardItemViewModel CreateItemViewModel(ClipboardItem item)
        => new(item, CopyAgainAsync, TogglePinAsync, DeleteAsync);

    private void OnTextCopied(object? sender, string text)
    {
        if (_isDisposed)
        {
            return;
        }

        _dispatcherQueue.TryEnqueue(async () => await AddCopiedTextAsync(text));
    }

    private async Task AddCopiedTextAsync(string text)
    {
        if (_isDisposed)
        {
            return;
        }

        var item = _taggingService.Classify(text);
        var existing = _allItems.FirstOrDefault(historyItem =>
            string.Equals(historyItem.Content, item.Content, StringComparison.Ordinal));

        if (existing is not null)
        {
            item.Id = existing.Id;
            item.IsPinned = existing.IsPinned;
            item.Tags = MergeTags(existing.Tags, item.Tags);
            _allItems.Remove(existing);
        }

        _allItems.Insert(0, item);

        TrimHistoryToLimit();

        await SaveAndRefreshAsync();
    }

    private async Task CopyAgainAsync(ClipboardItemViewModel item)
    {
        await _clipboardService.CopyTextAsync(item.Content);
        _ = item.ShowCopiedFeedbackAsync();
        StatusText = "Copied again";
    }

    private async Task TogglePinAsync(ClipboardItemViewModel item)
    {
        item.IsPinned = !item.IsPinned;
        await SaveAndRefreshAsync();
    }

    private async Task DeleteAsync(ClipboardItemViewModel item)
    {
        _allItems.RemoveAll(historyItem => historyItem.Id == item.Id);
        await SaveAndRefreshAsync();
    }

    private async Task ClearHistoryAsync()
    {
        _allItems.Clear();
        await SaveAndRefreshAsync();
    }

    private async Task SaveTagsAsync()
    {
        if (SelectedItem is null)
        {
            return;
        }

        var normalizedTags = NormalizeTags(EditableTagsText);
        SelectedItem.UpdateTags(normalizedTags);

        var model = _allItems.FirstOrDefault(item => item.Id == SelectedItem.Id);
        if (model is not null)
        {
            model.Tags = normalizedTags.ToList();
        }

        await SaveAndRefreshAsync();
        StatusText = "Tags updated";
    }

    private async Task SaveAndRefreshAsync()
    {
        try
        {
            TrimHistoryToLimit();
            await _historyRepository.SaveAsync(_allItems);
            RefreshVisibleItems();
            StatusText = $"{_allItems.Count} item{(_allItems.Count == 1 ? string.Empty : "s")} saved";
        }
        catch
        {
            StatusText = "Could not save clipboard history";
            RefreshVisibleItems();
        }
    }

    private void UpdateHistoryLimit(string value)
    {
        if (!int.TryParse(value, out var limit))
        {
            StatusText = "Enter a number for history limit";
            return;
        }

        _settings.HistoryLimit = NormalizeHistoryLimit(limit);
        _historyLimitText = _settings.HistoryLimit.ToString();
        OnPropertyChanged(nameof(HistoryLimitText));
        TrimHistoryToLimit();
        RefreshVisibleItems();
        _ = SaveSettingsAsync();
        _ = SaveAndRefreshAsync();
    }

    private async Task SaveSettingsAsync()
    {
        try
        {
            await _settingsService.SaveAsync(_settings);
        }
        catch
        {
            StatusText = "Could not save settings";
        }
    }

    private void TrimHistoryToLimit()
    {
        var limit = NormalizeHistoryLimit(_settings.HistoryLimit);
        if (_allItems.Count > limit)
        {
            _allItems.RemoveRange(limit, _allItems.Count - limit);
        }
    }

    private void SetSelectedItem(ClipboardItemViewModel? value, bool preserveEditorTextWhenSameItem)
    {
        var sameItem = _selectedItemId.HasValue &&
                       value is not null &&
                       _selectedItemId.Value == value.Id;

        if (!SetProperty(ref _selectedItem, value))
        {
            return;
        }

        _selectedItemId = value?.Id;
        OnPropertyChanged(nameof(HasSelectedItem));
        SaveTagsCommand.RaiseCanExecuteChanged();

        if (!sameItem || !preserveEditorTextWhenSameItem)
        {
            EditableTagsText = value is null ? string.Empty : string.Join(", ", value.Tags);
        }
    }

    private void RefreshVisibleItems()
    {
        var selectedItemId = _selectedItemId;

        Items.Clear();

        foreach (var item in _searchService.Search(_allItems, SearchText, _selectedFilter))
        {
            Items.Add(CreateItemViewModel(item));
        }

        var refreshedSelected = selectedItemId.HasValue
            ? Items.FirstOrDefault(item => item.Id == selectedItemId.Value)
            : null;

        SetSelectedItem(refreshedSelected, preserveEditorTextWhenSameItem: true);

        OnPropertyChanged(nameof(EmptyStateText));
        OnPropertyChanged(nameof(HasVisibleItems));
        OnPropertyChanged(nameof(IsEmptyStateVisible));
        ClearHistoryCommand.RaiseCanExecuteChanged();
    }

    private static IReadOnlyList<string> NormalizeTags(string rawTags)
        => rawTags
            .Split([','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(tag => tag.ToLowerInvariant().Replace(' ', '-'))
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static List<string> MergeTags(IEnumerable<string>? existingTags, IEnumerable<string>? newTags)
        => (existingTags ?? [])
            .Concat(newTags ?? [])
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .Select(tag => tag.Trim().ToLowerInvariant())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static int NormalizeHistoryLimit(int value)
        => Math.Clamp(value, MinimumHistoryLimit, MaximumHistoryLimit);
}
