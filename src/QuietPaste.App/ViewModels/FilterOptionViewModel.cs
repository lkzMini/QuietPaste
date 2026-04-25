using QuietPaste.App.Helpers;
using QuietPaste.App.Models;

namespace QuietPaste.App.ViewModels;

public sealed class FilterOptionViewModel : ViewModelBase
{
    private bool _isSelected;

    public FilterOptionViewModel(string label, HistoryFilter filter, Action<HistoryFilter> selectFilter)
    {
        Label = label;
        Filter = filter;
        SelectCommand = new RelayCommand(() => selectFilter(Filter));
    }

    public string Label { get; }

    public HistoryFilter Filter { get; }

    public RelayCommand SelectCommand { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}
