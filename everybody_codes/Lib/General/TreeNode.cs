namespace everybody_codes.Lib.General;

public class TreeNode<T>(T data)
{
    public List<TreeNode<T>> Children = new();
    public readonly T Data = data;
    public TreeNode<T>? Parent;
    public int Depth;

    public void AddChild(TreeNode<T> child)
    {
        Children.Add(child);
        child.Parent = this;
        child.Depth = Depth + 1;
    }
    
    public void AddNewChild(T data)
    {
        AddChild(new TreeNode<T>(data));
    }

    public List<List<T>> Flatten()
    {
        if (Children.Count == 0)
            return [[Data]];
        
        List<List<T>> lists = new();
        foreach (TreeNode<T> child in Children)
        foreach (List<T> list in child.Flatten())
        {
            List<T> clone = new List<T>(list);
            clone.Insert(0, Data);
            lists.Add(clone);
        }
        
        return lists;
    }

    public List<T> FullPath()
    {
        List<T> path = new List<T>(Depth);
        AddToPath(path);
        return path;
    }

    private void AddToPath(List<T> path)
    {
        path.Add(Data);
        if (Parent is not null)
            Parent.AddToPath(path);
    }
}