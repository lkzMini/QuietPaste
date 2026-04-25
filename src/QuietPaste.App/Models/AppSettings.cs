namespace QuietPaste.App.Models;

public sealed class AppSettings
{
    public int HistoryLimit { get; set; } = 250;

    public bool ClearHistoryOnExit { get; set; }
}
