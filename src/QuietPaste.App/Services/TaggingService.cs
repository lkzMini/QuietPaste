using System.Text.RegularExpressions;
using QuietPaste.App.Contracts;
using QuietPaste.App.Models;

namespace QuietPaste.App.Services;

public sealed partial class TaggingService : ITaggingService
{
    private const int LongTextThreshold = 500;

    public ClipboardItem Classify(string content)
    {
        var trimmed = content.Trim();
        var tags = new SortedSet<string>(StringComparer.OrdinalIgnoreCase) { "text" };
        var contentType = ClipboardContentType.PlainText;

        if (TryGetLinkHost(trimmed, out var host))
        {
            contentType = ClipboardContentType.Link;
            tags.Add("link");
            AddDomainTags(host, tags);
        }
        else if (EmailRegex().IsMatch(trimmed))
        {
            contentType = ClipboardContentType.Email;
            tags.Add("email");
        }
        else if (WindowsPathRegex().IsMatch(trimmed))
        {
            contentType = ClipboardContentType.WindowsPath;
            tags.Add("path");
            tags.Add("windows");
            tags.Add("file");
        }
        else if (PhoneRegex().IsMatch(trimmed))
        {
            contentType = ClipboardContentType.Phone;
            tags.Add("phone");
        }
        else if (LooksLikeCode(trimmed))
        {
            contentType = ClipboardContentType.Code;
            tags.Add("code");
        }

        if (trimmed.Length >= LongTextThreshold)
        {
            contentType = contentType == ClipboardContentType.PlainText
                ? ClipboardContentType.LongText
                : contentType;
            tags.Add("long-text");
        }

        return new ClipboardItem
        {
            Content = trimmed,
            ContentType = contentType,
            Tags = tags.ToList(),
            CreatedAt = DateTimeOffset.Now
        };
    }

    private static bool TryGetLinkHost(string value, out string host)
    {
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            host = uri.Host.ToLowerInvariant();
            return true;
        }

        host = string.Empty;
        return false;
    }

    private static void AddDomainTags(string host, ISet<string> tags)
    {
        if (host.Contains("youtube.com", StringComparison.OrdinalIgnoreCase) ||
            host.Contains("youtu.be", StringComparison.OrdinalIgnoreCase))
        {
            tags.Add("youtube");
            tags.Add("video");
        }

        if (host.Contains("github.com", StringComparison.OrdinalIgnoreCase))
        {
            tags.Add("github");
            tags.Add("code");
        }

        if (host.Contains("discord.com", StringComparison.OrdinalIgnoreCase) ||
            host.Contains("discord.gg", StringComparison.OrdinalIgnoreCase))
        {
            tags.Add("discord");
            tags.Add("chat");
        }

        if (host.Contains("reddit.com", StringComparison.OrdinalIgnoreCase))
        {
            tags.Add("reddit");
            tags.Add("discussion");
        }

        if (string.Equals(host, "x.com", StringComparison.OrdinalIgnoreCase) ||
            host.EndsWith(".x.com", StringComparison.OrdinalIgnoreCase) ||
            host.Contains("twitter.com", StringComparison.OrdinalIgnoreCase))
        {
            tags.Add("x");
            tags.Add("twitter");
            tags.Add("social");
        }

        if (host.Contains("mercadolibre.", StringComparison.OrdinalIgnoreCase) ||
            host.Contains("mercadolivre.", StringComparison.OrdinalIgnoreCase))
        {
            tags.Add("mercadolibre");
            tags.Add("shopping");
        }

        if (host.Contains("docs.google.com", StringComparison.OrdinalIgnoreCase))
        {
            tags.Add("google-docs");
            tags.Add("document");
        }

        if (host.Contains("notion.so", StringComparison.OrdinalIgnoreCase) ||
            host.Contains("notion.site", StringComparison.OrdinalIgnoreCase))
        {
            tags.Add("notion");
            tags.Add("notes");
        }
    }

    private static bool LooksLikeCode(string value)
    {
        if (value.Contains('\n') && CodeKeywordRegex().IsMatch(value))
        {
            return true;
        }

        return CodeShapeRegex().IsMatch(value);
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"^(?:[a-zA-Z]:\\|\\\\)[^\r\n<>:""|?*]+$")]
    private static partial Regex WindowsPathRegex();

    [GeneratedRegex(@"^\+?[\d\s().-]{7,}$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"\b(class|interface|namespace|using|public|private|const|let|var|function|return|if|else|for|while|async|await)\b", RegexOptions.IgnoreCase)]
    private static partial Regex CodeKeywordRegex();

    [GeneratedRegex(@"[{};]|=>|</?[a-z][\s\S]*>", RegexOptions.IgnoreCase)]
    private static partial Regex CodeShapeRegex();
}
