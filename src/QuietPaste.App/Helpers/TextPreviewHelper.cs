namespace QuietPaste.App.Helpers;

public static class TextPreviewHelper
{
    public static string CreatePreview(string content, int maxLength = 180)
    {
        var singleLine = string.Join(" ", content.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)).Trim();

        if (singleLine.Length <= maxLength)
        {
            return singleLine;
        }

        return string.Concat(singleLine.AsSpan(0, maxLength).TrimEnd(), "...");
    }
}
