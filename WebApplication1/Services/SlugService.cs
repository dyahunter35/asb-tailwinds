using System.Text;
using System.Text.RegularExpressions;

namespace WebApplication1.Services;

public class SlugService
{
    private static readonly Dictionary<char, string> ArabicMap = new()
    {
        ['ا'] = "a", ['أ'] = "a", ['إ'] = "a", ['آ'] = "a", ['ب'] = "b", ['ت'] = "t",
        ['ث'] = "th", ['ج'] = "j", ['ح'] = "h", ['خ'] = "kh", ['د'] = "d", ['ذ'] = "dh",
        ['ر'] = "r", ['ز'] = "z", ['س'] = "s", ['ش'] = "sh", ['ص'] = "s", ['ض'] = "d",
        ['ط'] = "t", ['ظ'] = "z", ['ع'] = "a", ['غ'] = "gh", ['ف'] = "f", ['ق'] = "q",
        ['ك'] = "k", ['ل'] = "l", ['م'] = "m", ['ن'] = "n", ['ه'] = "h", ['و'] = "w",
        ['ي'] = "y", ['ى'] = "a", ['ة'] = "h", ['ؤ'] = "w", ['ئ'] = "y", ['ء'] = ""
    };

    public string Generate(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return $"post-{DateTime.UtcNow:yyyyMMddHHmmss}";
        }

        var sb = new StringBuilder();
        foreach (var ch in input.ToLowerInvariant())
        {
            if (ArabicMap.TryGetValue(ch, out var mapped))
            {
                sb.Append(mapped);
            }
            else if (char.IsLetterOrDigit(ch))
            {
                sb.Append(ch);
            }
            else if (ch is ' ' or '-')
            {
                sb.Append('-');
            }
        }

        var slug = Regex.Replace(sb.ToString(), "-{2,}", "-").Trim('-');
        return string.IsNullOrEmpty(slug) ? $"post-{DateTime.UtcNow:yyyyMMddHHmmss}" : slug;
    }
}
