using everybody_codes.Lib.EC;

namespace everybody_codes.Story01.Quest02;

public class Part1() : Solution<(int id, (int rank, char symbol) node)[]>(1,2,1)
{
    private Node? LeftTree;
    private Node? RightTree;
    
    protected override string Solve()
    {
        bool left = true;

        LeftTree = null;
        RightTree = null;
        
        // build trees
        foreach (var nodeData in Input!)
        {
            Node node = new Node(nodeData.id, nodeData.node.rank, nodeData.node.symbol);
            if (left)
            {
                if (LeftTree is not null)
                    LeftTree.Add(node);
                else
                    LeftTree = node;
            }
            else
            {
                if (RightTree is not null)
                    RightTree.Add(node);
                else
                    RightTree = node;
            }
            left = !left;
        }
        
        // levelize
        List<Node>[] leftLevels = LeftTree!.Levelize();
        List<Node>[] rightLevels = RightTree!.Levelize();

        /*
        Console.WriteLine("-- left --");
        PrintLevels(leftLevels);
        Console.WriteLine("-- right --");
        PrintLevels(rightLevels);
        */
        
        List<Node> widestLeftLevel = leftLevels.MaxBy(x => x.Count)!;
        List<Node> widestRightLevel = rightLevels.MaxBy(x => x.Count)!;
        
        // retrieve message
        string leftMessage = string.Concat(widestLeftLevel.Select(x => x.Symbol));
        string rightMessage = string.Concat(widestRightLevel.Select(x => x.Symbol));
        
        return leftMessage + rightMessage;
    }
    
    protected override (int id, (int rank, char symbol) node)[] ParseInput(List<string> inputFile)
    {
        List<(int id, (int rank, char symbol))> nodes = new();

        foreach (string line in inputFile)
        {
            // ADD id=1 left=[160,E] right=[175,S]
            string[] data = line.Split();
            int id = int.Parse(data[1].Split('=')[1]);
            (int rank, char symbol) left = ParseNode(data[2].Split('=')[1]);
            (int rank, char symbol) right = ParseNode(data[3].Split('=')[1]);
            
            nodes.Add((id, left));
            nodes.Add((id, right));
        }
        
        return nodes.ToArray();
    }

    private (int rank, char symbol) ParseNode(string node)
    {
        string[] data = node[1..^1].Split(',');
        return (int.Parse(data[0]),data[1][0]);
    }

    private void PrintLevels(HashSet<Node>[] levels)
    {
        foreach (HashSet<Node> level in levels)
            Console.WriteLine(string.Join(' ', level.Select(x => x.Symbol)));
    }
}