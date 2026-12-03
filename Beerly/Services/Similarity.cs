namespace Beerly.Services
{
    public static class Similarity
    {
      
        public static bool IsNearDuplicate(string a, string b)
        {
            if (a == b) return true;

            var wordsA = a.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var wordsB = b.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var (shorter, longer) = wordsA.Length <= wordsB.Length ? (wordsA, wordsB) : (wordsB, wordsA);

            
            if (shorter.Length >= 2 && shorter.All(word => longer.Contains(word))) return true;

            
            var shortestLength = Math.Min(a.Length, b.Length);
            var allowed = shortestLength >= 8 ? 2 : shortestLength >= 5 ? 1 : 0;

            return allowed > 0
                && Math.Abs(a.Length - b.Length) <= allowed
                && Distance(a, b) <= allowed;
        }

        
        private static int Distance(string a, string b)
        {
            var previous = Enumerable.Range(0, b.Length + 1).ToArray();
            var current = new int[b.Length + 1];

            for (var i = 1; i <= a.Length; i++)
            {
                current[0] = i;

                for (var j = 1; j <= b.Length; j++)
                {
                    var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    current[j] = Math.Min(Math.Min(current[j - 1] + 1, previous[j] + 1), previous[j - 1] + cost);
                }

                (previous, current) = (current, previous);
            }

            return previous[b.Length];
        }
    }
}