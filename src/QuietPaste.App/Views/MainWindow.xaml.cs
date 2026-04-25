using Microsoft.UI.Xaml;
using QuietPaste.App.ViewModels;

namespace QuietPaste.App.Views;

public sealed partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new MainViewModel(DispatcherQueue);
        RootGrid.DataContext = _viewModel;
        Closed += OnClosed;
    }

    public void CloseForTesting()
    {
        _viewModel.Dispose();
        Close();
    }

    private void OnClosed(object sender, WindowEventArgs args)
    {
        Closed -= OnClosed;
        _viewModel.Dispose();
    }
}
