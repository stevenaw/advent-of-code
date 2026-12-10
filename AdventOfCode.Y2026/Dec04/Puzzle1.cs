namespace AdventOfCode.Y2026.Dec04
{
    internal class Puzzle1 : AdventPuzzle
    {
        protected override long Solve(IEnumerable<string> lines)
        {
            var sum = 0;
            foreach (var line in lines)
            {
                var minimumRepeatingPattern = FindMinimumRepeatingPattern(line);
                sum += minimumRepeatingPattern;
            }

            return sum;
        }

        private static int FindMinimumRepeatingPattern(string line)
        {
            const char Wildcard = '?';

            var lineSpan = line.AsSpan();
            var distinctChars = line.Where(static x => x != Wildcard).Distinct().ToArray();

            if (distinctChars.Length == 0 || distinctChars.Length == 1)
            {
                return 1;
            }

            // It's at least 2 chars, so pre-seed with the distinct chars to avoid generating permutations that don't contain all of them
            var previousPatterns = new List<string>(distinctChars.Select(x => x.ToString()));

            for (var patternLength = 2; patternLength <= line.Length; patternLength++)
            {
                var patterns = new List<string>();

                foreach (var character in distinctChars)
                {
                    foreach (var pattern in previousPatterns)
                    {
                        var newPattern = pattern + character;

                        if (IsValidPattern(newPattern, line))
                        {
                            return newPattern.Length;
                        }

                        patterns.Add(newPattern);
                    }
                }

                previousPatterns = patterns;
            }

            return int.MaxValue;

            static bool IsValidPattern(string pattern, ReadOnlySpan<char> lineSpan)
            {
                var patternSpan = pattern.AsSpan();

                while (!lineSpan.IsEmpty)
                {
                    var len = Math.Min(patternSpan.Length, lineSpan.Length);
                    for (var i = 0; i < len; i++)
                    {
                        if (lineSpan[i] != patternSpan[i] && lineSpan[i] != Wildcard)
                        {
                            return false;
                        }
                    }

                    lineSpan = lineSpan.Slice(len);
                }

                return true;
            }
        }
    }
}
