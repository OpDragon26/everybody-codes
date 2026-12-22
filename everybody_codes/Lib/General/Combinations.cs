namespace everybody_codes.Lib.General;

public static class Combinations
{
    public static List<List<T>> DistinctSourceCombinations<T>(IEnumerable<T[]> sources)
    {
        List<List<T>> combinations = [[]];

        foreach (T[] source in sources)
        {
            List<List<T>> updatedCombinations = new();
            
            foreach (T element in source)
            foreach (List<T> combination in combinations)
            {
                List<T> newCombination = [..combination];
                newCombination.Add(element);
                updatedCombinations.Add(newCombination);
            }
            
            combinations = updatedCombinations;
        }
        
        return combinations;
    }

    public static List<List<T>> DistinctSourceCombinations<T>(IEnumerable<T[]> sources, Func<List<T>, bool> validCombination)
    {
        List<List<T>> combinations = [[]];

        foreach (T[] source in sources)
        {
            List<List<T>> updatedCombinations = new();
            
            foreach (T element in source)
            foreach (List<T> combination in combinations)
            {
                List<T> newCombination = [..combination];
                newCombination.Add(element);
                if (validCombination(newCombination))
                    updatedCombinations.Add(newCombination);
            }
            
            combinations = updatedCombinations;
        }
        
        return combinations;
    }
}