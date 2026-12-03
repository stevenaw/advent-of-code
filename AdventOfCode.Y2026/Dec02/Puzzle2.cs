namespace AdventOfCode.Y2026.Dec02
{
    internal class Puzzle2 : AdventPuzzle
    {
        private static ReadOnlySpan<char> Pattern => ['r', 'o', 'y', 'g', 'b', 'v'];
        private static ReadOnlySpan<char> ReversedPattern => ['r', 'v', 'b', 'g', 'y', 'o'];

        private static readonly IComparer<char> _comparer = Comparer<char>.Create((x, y) =>
        {
            var xIdx = ReversedPattern.IndexOf(x);
            var yIdx = ReversedPattern.IndexOf(y);

            return xIdx.CompareTo(yIdx);
        });

        protected override long Solve(IEnumerable<string> lines)
        {
            var input = lines.First().ToCharArray();
            Array.Sort(input, _comparer);

            var distance = 0;
            var idx = 0;

            for (var i = 0; i < input.Length; i++)
            {
                var next = input[i];
                var nextIdx = Pattern.IndexOf(next);

                var diff = nextIdx - idx;
                if (diff <= 0)
                {
                    diff += Pattern.Length;
                }

                distance += diff;
                idx = nextIdx;
            }

            return distance;
        }
    }
}
