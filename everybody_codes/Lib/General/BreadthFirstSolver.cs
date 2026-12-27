namespace everybody_codes.Lib.General;

public class BreadthFirstSolver<TGrid>(
        TGrid[,] grid, 
        Func<TreeNode<(int x, int y)>, bool> endCondition,
        Func<TreeNode<(int x, int y)>, bool> successCondition,
        Func<(int x, int y), IEnumerable<(int x, int y)>> directions
    )
{
    Queue<TreeNode<(int x, int y)>> Queue = new();
    
    private List<TreeNode<(int x, int y)>> AllPathsFrom(TreeNode<(int x, int y)> node)
    {
        List<TreeNode<(int x, int y)>> nodes = new();
        foreach (var coord in directions(node.Data).Where(WithinRange))
        {
            TreeNode<(int x, int y)> child = new(coord);
            Queue.Enqueue(child);
            node.AddChild(child);
            nodes.Add(child);
        }
        return nodes;
    }

    public TreeNode<(int x, int y)> SolveAllPaths((int x, int y) startPoint)
    {
        Queue = new();
        TreeNode<(int x, int y)> root = new(startPoint);
        Queue.Enqueue(root);
        while (Queue.Count > 0)
        {
            TreeNode<(int x, int y)> node = Queue.Dequeue();
            if (endCondition(node))
                continue;
            AllPathsFrom(node);
        }
        return root;
    }

    public List<List<(int x, int y)>> SolveSuccessfulPath((int x, int y) startPoint)
    {
        Queue = new();
        TreeNode<(int x, int y)> root = new(startPoint);
        Queue.Enqueue(root);
        List<TreeNode<(int x, int y)>> successful = [];
        while (Queue.Count > 0)
        {
            TreeNode<(int x, int y)> node = Queue.Dequeue();
            if (endCondition(node))
                continue;
            successful.AddRange(AllPathsFrom(node).Where(successCondition));
            if (successful.Count > 1)
                return successful.Select(n => n.FullPath()).ToList();
        }
        throw new Exception("None found");
    }

    private bool WithinRange((int x, int y) coords)
    {
        return coords.x >= 0 && coords.x < grid.GetLength(0)
            && coords.y >= 0 && coords.y < grid.GetLength(1);
    }
}