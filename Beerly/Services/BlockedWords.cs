using System.Text;

namespace Beerly.Services
{
    
    public class BlockedWords
    {
        private const int SubstringMinLength = 7;

        private readonly HashSet<string> _words = new();
        private readonly List<string> _phrases = new();
        private readonly List<string> _longWords = new();

        public BlockedWords(IWebHostEnvironment environment, ILogger<BlockedWords> logger)
        {
            var folder = Path.Combine(environment.ContentRootPath, "Data", "BlockedWords");

            if (!Directory.Exists(folder) || Directory.GetFiles(folder, "*.txt").Length == 0)
            {
                logger.LogError("No blocked-word lists found in {Folder}; the profanity check is OFF.", folder);
                return;
            }

            foreach (var file in Directory.GetFiles(folder, "*.txt"))
            {
                foreach (var line in File.ReadLines(file))
                {
                    var entry = NameNormalizer.Normalize(line);
                    if (entry.Length < 3) continue;

                    if (entry.Contains(' '))
                    {
                        _phrases.Add(entry);
                    }
                    else
                    {
                        _words.Add(entry);
                        if (entry.Length >= SubstringMinLength) _longWords.Add(entry);
                    }
                }
            }

            logger.LogInformation("Loaded {Words} blocked words and {Phrases} phrases.", _words.Count, _phrases.Count);
        }

        public bool Contains(string text)
        {
            if (_words.Count == 0 && _phrases.Count == 0) return false;

            var normalized = NameNormalizer.Normalize(text.Replace('@', 'a').Replace('$', 's'));
            var tokens = MergeSingleLetters(normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries));

            
            return Hit(tokens) || Hit(Decode(tokens));
        }

        private bool Hit(string[] tokens)
        {
            if (tokens.Any(token => _words.Contains(token))) return true;

            var joined = " " + string.Join(' ', tokens) + " ";
            if (_phrases.Any(phrase => joined.Contains(" " + phrase + " "))) return true;

            
            var collapsed = string.Concat(tokens);
            return _longWords.Any(word => collapsed.Contains(word));
        }

       
        private static string[] MergeSingleLetters(string[] tokens)
        {
            var result = new List<string>();
            var run = new StringBuilder();

            foreach (var token in tokens)
            {
                if (token.Length == 1 && char.IsLetter(token[0]))
                {
                    run.Append(token);
                    continue;
                }

                if (run.Length > 0)
                {
                    result.Add(run.ToString());
                    run.Clear();
                }

                result.Add(token);
            }

            if (run.Length > 0) result.Add(run.ToString());
            return result.ToArray();
        }

        
        private static string[] Decode(string[] tokens) =>
            tokens.Select(token => token.Any(char.IsLetter)
                ? new string(token.Select(c => c switch
                {
                    '0' => 'o',
                    '1' => 'i',
                    '3' => 'e',
                    '4' => 'a',
                    '5' => 's',
                    '7' => 't',
                    _ => c
                }).ToArray())
                : token).ToArray();
    }
}