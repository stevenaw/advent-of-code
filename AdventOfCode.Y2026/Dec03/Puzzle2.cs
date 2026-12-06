namespace AdventOfCode.Y2026.Dec03
{
    internal class Puzzle2 : AdventPuzzle
    {
        record Tree(int Row, int Col);

        protected override long Solve(IEnumerable<string> lines)
        {
            int width = 0;
            int height = 0;

            var rowMajorForest = new Dictionary<int, Tree>();
            var forest = new List<Tree>();

            var count = 0;

            // Build a list of trees instead of a 2D array. This will allow us to search for squares more easily.
            // They will naturally be added in row-major order, so we can search for squares by looking for trees in the same row and then checking for trees below them.
            // Index will be the row-major index of the tree, which is row * width + col.
            foreach (var line in lines)
            {
                width = line.Length;

                for (var i = 0; i < width; i++)
                {
                    if (line[i] == '#')
                    {
                        var tree = new Tree(height, i);

                        forest.Add(tree);
                        rowMajorForest.Add(height * width + i, tree);
                    }
                }

                height++;
            }

            for (var i = 0; i < forest.Count; i++)
            {
                var tree = forest[i];

                // Search for further trees
                for (var j = i + 1; j < forest.Count; j++)
                {
                    var tree2 = forest[j];
                    if (tree2.Col > tree.Col)
                    {
                        // These will be positive based on search order
                        var diffX = tree2.Col - tree.Col;
                        var diffY = tree2.Row - tree.Row;

                        var expectedRow = tree2.Row + diffX;
                        var expectedCol = tree2.Col - diffY;
                        if (!ValidRowAndColumn(expectedRow, expectedCol) || !rowMajorForest.ContainsKey(expectedRow * width + expectedCol))
                        {
                            continue;
                        }

                        expectedRow = tree.Row + diffX;
                        expectedCol = tree.Col - diffY;
                        if (!ValidRowAndColumn(expectedRow, expectedCol) || !rowMajorForest.ContainsKey(expectedRow * width + expectedCol))
                        {
                            continue;
                        }

                        // We have a square!
                        count++;
                    }
                }
            }

            bool ValidRowAndColumn(int row, int col)
            {
                return row >= 0 && col >= 0 && row < height && col < width;
            }

            return count;
        }
    }
}
