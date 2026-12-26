namespace everybody_codes.Story02.Quest02;

public class RepeatingUnit<T>(T[] baseArray)
{
    private readonly T[] BaseArray = baseArray;
    private List<T>? ModifiedList = null;
    private bool Modified => ModifiedList is not null;
    public int Count => Modified ? ModifiedList!.Count : BaseArray.Length;
    
    public T this[Index index]
    {
        get => Modified ? ModifiedList![index] : BaseArray[index];
        set
        {
            Modify();
            ModifiedList![index] = value;
        }
    }
    
    public T this[int index]
    {
        get => Modified ? ModifiedList![index] : BaseArray[index];
        set
        {
            Modify();
            ModifiedList![index] = value;
        }
    }

    private void Modify()
    {
        if (!Modified) 
            ModifiedList = BaseArray.ToList();
    }

    public void Remove(T item)
    {
        Modify();
        ModifiedList!.Remove(item);
    }
    
    public void RemoveAt(int index)
    {
        Modify();
        ModifiedList!.RemoveAt(index);
    }

    public bool ContainsIndex(int index)
    {
        return index >= 0 && index < Count;
    }
}