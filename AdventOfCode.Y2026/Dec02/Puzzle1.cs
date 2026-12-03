namespace AdventOfCode.Y2026.Dec02
{
    internal class Puzzle1 : AdventPuzzle
    {
        private static ReadOnlySpan<char> Pattern => ['r', 'o', 'y', 'g', 'b', 'v'];

        protected override long Solve(IEnumerable<string> lines)
        {
            var input = lines.First();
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
