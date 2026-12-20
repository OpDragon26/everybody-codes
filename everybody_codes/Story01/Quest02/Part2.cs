using everybody_codes.Lib.EC;

namespace everybody_codes.Story01.Quest02;

public class Part2() : Solution<NodeData[]>(1,2,2)
{
    private Node? LeftTree;
    private Node? RightTree;
    private List<Node> Nodes = new();
    
    protected override string Solve()
    {
        bool left = true;

        LeftTree = null;
        RightTree = null;
        Nodes = new();

        // build trees
        foreach (var nodeData in Input!)
        {
            if (nodeData.IsSwap())
            {
                Swap swap = (Swap)nodeData;
                Swap(swap.Id);
            }
            else
            {
                Add nodeInfo = (Add)nodeData;
                Node node = new Node(nodeInfo.Id, nodeInfo.Rank, nodeInfo.Symbol);
                Nodes.Add(node);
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

    private void Swap(int id)
    {
        id--;
        Node left = Nodes[id * 2];
        Node right = Nodes[id * 2 + 1];
        left.PartialSwap(right);
    }

    protected override NodeData[] ParseInput(List<string> inputFile)
    {
        List<NodeData> instructions = new();
        foreach (string line in inputFile)
            instructions.AddRange(NodeData.Parse(line));
        return instructions.ToArray();
    }
}