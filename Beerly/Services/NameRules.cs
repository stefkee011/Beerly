using System.Text.RegularExpressions;

namespace Beerly.Services
{
    public static class NameRules
    {
        
        private static readonly Regex Allowed =
            new(@"^[\p{L}\p{N}\p{M} .,'’&()\-/]+$", RegexOptions.Compiled);

        // "aaaa", "----", "!!!!"....
        private static readonly Regex Repeated = new(@"(.)\1{3,}", RegexOptions.Compiled);

        
        private static readonly string[] KeyboardMash =
        {
            "asdf", "sdfg", "dfgh", "fghj", "ghjk", "hjkl", "qwer", "tyui", "yuio",
            "uiop", "zxcv", "xcvb", "cvbn", "vbnm", "yxcv", "qwertz"
        };

        public static string Clean(string text) => Regex.Replace(text.Trim(), @"\s+", " ");

        
        public static string? Check(string cleaned, int minLength, int maxLength, BlockedWords blocked)
        {
            if (cleaned.Length < minLength) return "too_short";
            if (cleaned.Length > maxLength) return "too_long";
            if (!Allowed.IsMatch(cleaned)) return "bad_characters";
            if (cleaned.Count(char.IsLetter) < 2) return "too_short";
            if (Repeated.IsMatch(cleaned)) return "repeated_characters";

            var normalized = NameNormalizer.Normalize(cleaned);
            if (KeyboardMash.Any(mash => normalized.Contains(mash))) return "not_allowed";

            
            if (blocked.Contains(cleaned)) return "not_allowed";

            return null;
        }
    }
}