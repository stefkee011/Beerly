using System.Globalization;
using System.Text;

namespace Beerly.Services
{
    public static class NameNormalizer
    {
        //Turning messy names into clean ones
        public static string Normalize(string text)
        {
            var lowered = text.Trim().ToLowerInvariant()
                .Replace("đ", "dj").Replace("ł", "l").Replace("ø", "o")
                .Replace("ß", "ss").Replace("æ", "ae").Replace("œ", "oe");

            var decomposed = lowered.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(decomposed.Length);
            var lastWasSpace = true;

            foreach (var c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;

                if (char.IsLetterOrDigit(c))
                {
                    builder.Append(c);
                    lastWasSpace = false;
                }
                else if (c == '&')
                {
                    builder.Append(lastWasSpace ? "and " : " and ");
                    lastWasSpace = true;
                }
                else if (!lastWasSpace)
                {
                    builder.Append(' ');
                    lastWasSpace = true;
                }
            }

            return builder.ToString().Trim();
        }
    }
}