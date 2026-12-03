namespace AdventOfCode.Y2026.Dec01
{
    internal class Puzzle1 : AdventPuzzle
    {
        protected override long Solve(IEnumerable<string> lines)
        {
            var result = lines
                .Select(int.Parse)
                .GroupBy(x => x)
                .OrderByDescending(c => c.Count())
                .Select(c => c.Key)
                .Take(3);

            return result.MultiplyAll();
        }
    }
}
