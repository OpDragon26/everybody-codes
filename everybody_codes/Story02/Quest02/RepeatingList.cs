namespace everybody_codes.Story02.Quest02;

public class RepeatingList<T>
{
    public int Count { get; private set; }
    private T[] Base;
    private readonly List<RepeatingUnit<T>> Units;

    public T this[int index]
    {
        get => GetUnitWithIndex(index, out var local)[local];
        set => GetUnitWithIndex(index, out var local)[local] = value;
    }

    public void RemoveAt(int index)
    {
        RepeatingUnit<T> unit = GetUnitWithIndex(index, out var local);
        unit.RemoveAt(local);
        if (unit.Count == 0)
            Units.Remove(unit);
        Count--;
    }
    
    public RepeatingList(T[] baseArray, int repetitions)
    {
        Base = baseArray;
        Count = repetitions * baseArray.Length;
        Units = new List<RepeatingUnit<T>>(repetitions);
        for (int i = 0; i < repetitions; i++)
            Units.Add(new RepeatingUnit<T>(baseArray));
    }

    private RepeatingUnit<T> GetUnitWithIndex(int index, out int localIndex)
    {
        foreach (RepeatingUnit<T> unit in Units)
        {
            if (unit.ContainsIndex(index))
            {
                localIndex = index;
                return unit;
            }
            index -= unit.Count;
        }
        
        throw new IndexOutOfRangeException(index.ToString());
    }
}