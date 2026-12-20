namespace everybody_codes.Story01.Quest02;

public abstract class NodeData
{
    public abstract bool IsSwap();

    public static IEnumerable<NodeData> Parse(string line)
    {
        string[] parts = line.Split();
        if (parts[0].Equals("ADD"))
        {
            string[] data = line.Split();
            int id = int.Parse(data[1].Split('=')[1]);
            (int rank, char symbol) left = ParseNode(data[2].Split('=')[1]);
            (int rank, char symbol) right = ParseNode(data[3].Split('=')[1]);
            
            yield return new Add((id, left));
            yield return new Add((id, right));
        }
        else // SWAP
            yield return new Swap(int.Parse(parts[1]));
    }
    
    private static (int rank, char symbol) ParseNode(string node)
    {
        string[] data = node[1..^1].Split(',');
        return (int.Parse(data[0]),data[1][0]);
    }
}

public class Swap(int id) : NodeData
{
    public readonly int Id = id;
    public override bool IsSwap() => true;
}

public class Add((int id, (int rank, char symbol) node) data) : NodeData
{
    public readonly int Id = data.id;
    public readonly int Rank = data.node.rank;
    public readonly char Symbol = data.node.symbol;
    public override bool IsSwap() => false;
}