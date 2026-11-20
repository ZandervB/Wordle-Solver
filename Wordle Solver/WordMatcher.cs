namespace Wordle_Solver
{
    internal static class WordMatcher
    {
        public const int WordLength = 5;

        public static List<string> FindMatches(IEnumerable<string> words, char?[] green, char?[] yellow, IEnumerable<char> grey)
        {
            Dictionary<char, int> maxCounts = grey
                .Distinct()
                .ToDictionary(c => c, c => green.Count(g => g == c) + yellow.Count(y => y == c));

            return words.Where(word => IsMatch(word, green, yellow, maxCounts)).ToList();
        }

        public static string? SuggestGuess(IReadOnlyCollection<string> words)
        {
            int[] letterCounts = new int[26];
            int[,] positionCounts = new int[WordLength, 26];
            foreach (string word in words)
            {
                for (int i = 0; i < WordLength; i++)
                {
                    positionCounts[i, word[i] - 'a']++;
                }
                foreach (char c in word.Distinct())
                {
                    letterCounts[c - 'a']++;
                }
            }

            return words.MaxBy(word =>
                word.Distinct().Sum(c => letterCounts[c - 'a'])
                + Enumerable.Range(0, WordLength).Sum(i => positionCounts[i, word[i] - 'a']));
        }

        public static string? FindConflict(char?[] green, char?[] yellow)
        {
            for (int i = 0; i < WordLength; i++)
            {
                if (green[i] is char g && yellow[i] == g)
                {
                    return $"'{char.ToUpperInvariant(g)}' cannot be both green and yellow in position {i + 1}.";
                }
            }
            return null;
        }

        private static bool IsMatch(string word, char?[] green, char?[] yellow, Dictionary<char, int> maxCounts)
        {
            for (int i = 0; i < WordLength; i++)
            {
                if (green[i] is char g && word[i] != g)
                {
                    return false;
                }
                if (yellow[i] is char y && (word[i] == y || !word.Contains(y)))
                {
                    return false;
                }
            }

            foreach ((char letter, int max) in maxCounts)
            {
                if (word.Count(c => c == letter) > max)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
