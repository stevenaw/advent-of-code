namespace AdventOfCode.Y2026.Dec03
{
    internal class Puzzle1 : AdventPuzzle
    {
        protected override long Solve(IEnumerable<string> lines)
        {
            const int width = 141;

            var forest = new List<bool[]>();
            var count = 0;

            foreach(var line in lines)
            {
                var row = new bool[width];
                for (var i = 0; i < width; i++)
                {
                    row[i] = line[i] == '#';
                }
                forest.Add(row);
            }

            for(var i = 0; i < forest.Count; i++)
            {
                // Start from end of row and find two trees. Then check if there is a tree below them.
                // Startign from end allows lastIndexof = -1 to naturally terminate the loop.

                var i2 = Array.LastIndexOf(forest[i], true);
                while (i2 > 0)
                {
                    var i1 = Array.LastIndexOf(forest[i], true, i2 - 1);
                    while (i1 >= 0)
                    {
                        // We have two trees at top, i1 and i2. Check if there is a tree below them.
                        // For a square we can jump right to expected row.
                        var length = i2 - i1;
                        if (i + length < forest.Count)
                        {
                            if (forest[i + length][i1] && forest[i + length][i2])
                            {
                                count++;
                            }
                        }

                        if (i1 == 0)
                        {
                            break;
                        }
                        i1 = Array.LastIndexOf(forest[i], true, i1 - 1);
                    }

                    i2 = Array.LastIndexOf(forest[i], true, i2 - 1);
                }
            }

            return count;
        }
    }
}
