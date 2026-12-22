using everybody_codes.Lib.EC;

namespace everybody_codes.Story02.Quest01;

public class Part2() : Solution<(bool[,] machine, string[] coins)>(2,1,2)
{
    protected override string Solve()
    {
        int tossSlots = (Input.machine.GetLength(0) + 1) / 2;
        int totalWon = 0;
        foreach (string coin in Input.coins)
        {
            int won = int.MinValue;
            for (int toss = 1; toss <= tossSlots; toss++)
            {
                int final = ExitsAt(coin, toss);
                won = Math.Max(won, CoinsWon(final, toss));
            }
            totalWon += won;
        }
        return totalWon.ToString();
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