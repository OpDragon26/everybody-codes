namespace everybody_codes.Lib.General;

public static class GridUtils
{
    public static int Count<T>(this T[,] array, Func<T, bool> predicate)
    {
        int count = 0;
        for (int i = 0; i < array.GetLength(0); i++)
        for (int j = 0; j < array.GetLength(1); j++)
            if (predicate(array[i, j]))
                count++;
        return count;
    }

    public static void Replace<T>(this T[,] array, T from, T newItem) where T : IEquatable<T>
    {
        for (int i = 0; i < array.GetLength(0); i++)
        for (int j = 0; j < array.GetLength(1); j++)
            if (array[i, j].Equals(from))
                array[i, j] = newItem;
    }
}