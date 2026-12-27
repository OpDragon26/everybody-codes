using System.Collections;

namespace everybody_codes.Lib.General;

public class Ordering<T> : IEnumerable<T> where T : notnull
{
    private readonly List<T> Order = new();
    private readonly Dictionary<T, int> Listing = new();
    public int Count => Order.Count;

    public void Add(T item)
    {
        if (!Listing.ContainsKey(item))
        {
            Order.Add(item);
            Listing.Add(item, Listing.Count);
        }
    }

    public bool Contains(T item)
    {
        return Listing.ContainsKey(item);
    }
    
    public T this[int i] => Order[i];
    public T this[Index i] => Order[i];
    public int IndexOf(T item) => Listing.GetValueOrDefault(item, -1);
    public override string ToString()
    {
        return string.Join(',', Order);
    }

    public string ToString(Func<T, string> selector)
    {
        return string.Join(',', Order.Select(selector));
    }

    public IEnumerator GetEnumerator()
    {
        return Order.GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return Order.GetEnumerator();
    }
}