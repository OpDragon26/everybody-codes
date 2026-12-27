using everybody_codes.Lib.EC;
using everybody_codes.Lib.General;

namespace everybody_codes.Story02.Quest03;

public class Part3() : Solution<(BufferedDie[] dice, byte[,] map)>(2,3,3)
{
    protected override string Solve()
    {
        bool[,] explored = new bool[Input.map.GetLength(0), Input.map.GetLength(1)];
        foreach (BufferedDie die in Input.dice)
        {
            BreadthFirstSolver<byte> solver = new BreadthFirstSolver<byte>(
                Input.map,
                node => ValidNode(node, die),
                node => false,
                Directions
            );

            for (int x = 0; x < Input.map.GetLength(0); x++)
            for (int y = 0; y < Input.map.GetLength(1); y++)
            {
                TreeNode<(int x, int y)> node = solver.SolveAllPaths((x, y));
                if (!ValidNode(node, die))
                    continue;
                List<List<(int x, int y)>> paths = node.Flatten();
                foreach (List<(int x, int y)> path in paths)
                foreach ((int x, int y) pos in path)
                    explored[pos.x, pos.y] = true;

                Console.WriteLine($"<- {x},{y} ->");
                Console.WriteLine(string.Join('\n', paths.Select(path => string.Join(' ', path))));
            }
        }
        
        return explored.Count(x => x).ToString();
    }

    private bool ValidNode(TreeNode<(int x, int y)> node, BufferedDie die) => Input.map[node.Data.x, node.Data.y] != die[node.Depth];
    
    protected override (BufferedDie[] dice, byte[,] map) ParseInput(List<string> inputFile)
    {
        IEnumerable<string> diceRows = inputFile.Where(x => x.Contains('='));
        string[] gridRows = inputFile.Where(x => !x.Contains('=') && x.Length > 2).ToArray();
        
        BufferedDie[] dice = diceRows
            .Select(line =>
            {
                string[] parts = line.Split(": ");
                int index = int.Parse(parts[0]);

                string[] data = parts[1].Split();
                int[] faces = ParseFaces(data[0]);
                int seed = int.Parse(data[1].Split('=')[1]);
            
                return new BufferedDie(index, faces, seed);
            })
            .ToArray();

        byte[,] map = new byte[gridRows[0].Length, gridRows.Length];
        for (int x = 0; x < gridRows[0].Length; x++)
        for (int y = 0; y < gridRows.Length; y++)
            map[x, y] = gridRows[y][x].AsNumber();

        return (dice, map);
    }
    
    private int[] ParseFaces(string faces)
    {
        string stripped = faces.Split('=')[1][1..^1];
        return stripped.Split(',').Select(int.Parse).ToArray();
    }

    private static readonly (int x, int y)[] Offsets = [(0,0), (0,1), (1,0), (0,-1), (-1, 0)];

    private static IEnumerable<(int x, int y)> Directions((int x, int y) pos) =>
        Offsets.Select(offset => pos.Offset(offset));
}