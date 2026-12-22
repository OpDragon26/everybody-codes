using everybody_codes.Lib.EC;
using everybody_codes.Lib.General;

namespace everybody_codes.Story02.Quest01;

public class Part3() : Solution<(bool[,] machine, string[] coins)>(2,1,3)
{
    protected override string Solve()
    {
        (int slot, int won)[][] highestTossSlots = new (int slot, int won)[6][];
        (int slot, int won)[][] lowestTossSlots = new (int slot, int won)[6][];
        
        int tossSlots = (Input.machine.GetLength(0) + 1) / 2;
        int i = 0;
        foreach (string coin in Input.coins)
        {
            Dictionary<int, int> rewards = new();
            for (int toss = 1; toss <= tossSlots; toss++)
                rewards.Add(toss, CoinsWon(ExitsAt(coin, toss), toss));
            highestTossSlots[i] = rewards
                .OrderByDescending(x => x.Value)
                .Take(6)
                .Select(x => (x.Key, x.Value))
                .ToArray();
            lowestTossSlots[i++] = rewards
                .OrderBy(x => x.Value)
                .Take(6)
                .Select(x => (x.Key, x.Value))
                .ToArray();
        }

        List<List<(int slot, int won)>> maxCombinations = Combinations.DistinctSourceCombinations(highestTossSlots, ValidCombination);
        List<List<(int slot, int won)>> minCombinations = Combinations.DistinctSourceCombinations(lowestTossSlots, ValidCombination);

        int maxScore = maxCombinations
            .Max(combination => combination.Sum(x => x.won));
        int minScore = minCombinations
            .Min(combination => combination.Sum(x => x.won));
        return $"{minScore} {maxScore}";
    }

    private bool ValidCombination(List<(int slot, int won)> combination)
    {
        HashSet<int> slots = new HashSet<int>(combination.Select(x => x.slot));
        return slots.Count == combination.Count;
    }

    private int ExitsAt(string coin, int toss)
    {
        int exitIndex = Input.machine.GetLength(1) - 1;
        (int x, int y) pos = (GetXOfSlot(toss), -1);
        foreach (char instruction in coin)
        {
            while (pos.y < exitIndex && !Input.machine[pos.x, pos.y + 1])
                pos = (pos.x, pos.y + 1);
            if (pos.y == exitIndex)
                break;
                
            pos = Step(pos, instruction);
                
            if (pos.y == exitIndex)
                break;
        }

        return GetSlotIndex(pos.x);
    }

    private (int x, int y) Step((int x, int y) current, char instruction)
    {
        // handle hitting the wall
        int width = Input.machine.GetLength(0) - 1;
        if (instruction == 'L')
            return current.x == 0 ? Step(current, 'R') : (current.x - 1, current.y + 1);
        if (instruction == 'R')
            return current.x == width ? Step(current, 'L') : (current.x + 1, current.y + 1);
        throw new Exception($"Invalid instruction {instruction}");
    }
    
    private int CoinsWon(int final, int toss)
    {
        return Math.Max(final * 2 - toss, 0);
    }

    private int GetXOfSlot(int index) => index * 2 - 2;
    private int GetSlotIndex(int x) => x / 2 + 1;

    protected override (bool[,] machine, string[] coins) ParseInput(List<string> inputFile)
    {
        List<string> machineStrings = new();
        List<string> coins = new();

        foreach (string line in inputFile)
        {
            if (line.StartsWith('*') || line.StartsWith('.'))
                machineStrings.Add(line);
            else if (line.StartsWith('R') || line.StartsWith('L'))
                coins.Add(line);
        }

        bool[,] machine = new bool[machineStrings[0].Length, machineStrings.Count];
        for (int x = 0; x < machine.GetLength(0); x++)
        for (int y = 0; y < machine.GetLength(1); y++)
            machine[x, y] = machineStrings[y][x] == '*';
        
        return (machine, coins.ToArray());
    }
}