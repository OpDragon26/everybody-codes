namespace everybody_codes.Story01.Quest02;

public class Node(int id, int rank, char symbol)
{
    public int Id = id;
    public char Symbol = symbol;
    public int Rank = rank;
    public int Level;
    
    public Node? Parent;
    public Node? Right;
    public Node? Left;

    public void Add(Node child)
    {
        if (child.Rank > Rank)
        {
            if (Right == null)
            {
                child.AddTo(this);
                Right = child;
            }
            else
                Right.Add(child);
            
        }
        else if (child.Rank < Rank)
        {
            if (Left == null)
            {
                child.AddTo(this);
                Left = child;
            }
            else
                Left.Add(child);
        }
        else
            throw new ArgumentException("Child rank is equal to rank");
    }

    public void PartialSwap(Node other)
    {
        (Symbol, other.Symbol) = (other.Symbol, Symbol);
        (Rank, other.Rank) = (other.Rank, Rank);
    }

    public void TotalSwap(Node other)
    {
        (Symbol, other.Symbol) = (other.Symbol, Symbol);
        (Rank, other.Rank) = (other.Rank, Rank);
        (Left, other.Left) = (other.Left, Left);
        (Right, other.Right) = (other.Right, Right);
        
        FixParents();
        other.FixParents();
        RecalculateLevels();
    }

    private void FixParents()
    {
        if (Right != null)
            Right.AddTo(this);
        if (Left != null)
            Left.AddTo(this);
    }

    private void FixLevels()
    {
        if (Parent == null)
            Level = 0;
        if (Right != null)
        {
            Right.Level = Level + 1;
            Right.FixLevels();
        }

        if (Left != null)
        {
            Left.Level = Level + 1;
            Left.FixLevels();
        }
    }
    
    private void RecalculateLevels()
    {
        if (Parent != null)
            Parent.RecalculateLevels();
        else
            FixLevels();
    }

    private void AddTo(Node parent)
    {
        Level = parent.Level + 1;
        Parent = parent;
    }

    public List<Node>[] Levelize()
    {
        List<List<Node>> levels = new();
        Levelize(levels, Level);
        return levels.ToArray();
    }

    private void Levelize(List<List<Node>> levels, int rootLevel)
    {
        //Console.WriteLine($"id: {Id} - {Left is not null} {Right is not null}");
        
        int localLevel = Level - rootLevel;
        if (levels.Count <= localLevel)
            levels.Add(new());
        levels[localLevel].Add(this);
        if (Left != null)
            Left.Levelize(levels, rootLevel);
        if (Right != null)
            Right.Levelize(levels, rootLevel);
    }
}