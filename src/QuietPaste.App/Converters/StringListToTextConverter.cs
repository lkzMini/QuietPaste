using Microsoft.UI.Xaml.Data;

namespace QuietPaste.App.Converters;

public sealed class StringListToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
        => value is IEnumerable<string> tags ? string.Join("  -  ", tags) : string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}
