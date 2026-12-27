using everybody_codes.Lib.EC;
using everybody_codes.Lib.General;

namespace everybody_codes.Story02.Quest03;

public class Part2() : Solution<(Die[] dice, byte[] raceTrack)>(2,3,2)
{
    private Ordering<Die> Order = new();
    protected override string Solve()
    {
        Dictionary<Die, int> positions = Input.dice.ToDictionary(x => x, x => 0);
        Order = new();

        int i = 0;
        while (Ongoing)
        {
            bool anyChanged = false;
            foreach (Die die in Input.dice)
            {
                int position = positions[die];
                if (position == Input.raceTrack.Length)
                {
                    Order.Add(die);
                    continue;
                }
                
                long result = die.RollNext();
                if (result == Input.raceTrack[position])
                {
                    die.PreviousSuccessful = true;
                    positions[die]++;
                    anyChanged = true;
                }
                else
                    die.PreviousSuccessful = false;
            }

            /*
            i++;
            if (anyChanged)
            {
                Console.Write($"{i}: ");
                foreach (Die die in Input.dice)
                    Console.Write(Order.Contains(die) ? " - " : die.PreviousSuccessful ? $"[{die.Previous}]" : $" {die.Previous} ");
                Console.WriteLine();
                //Console.WriteLine(Order.ToString(die => die.Index.ToString()));
            }
            */
        }
        
        return Order.ToString(die => die.Index.ToString());
    }

    private bool Ongoing => Order.Count != Input.dice.Length;

    protected override (Die[] dice, byte[] raceTrack) ParseInput(List<string> inputFile)
    {
        Die[] dice = inputFile
            .Where(x => x.Contains('='))
            .Select(line =>
        {
            string[] parts = line.Split(": ");
            int index = int.Parse(parts[0]);

            string[] data = parts[1].Split();
            int[] faces = ParseFaces(data[0]);
            int seed = int.Parse(data[1].Split('=')[1]);
            
            return new Die(index, faces, seed);
        })
            .ToArray();
        byte[] raceTrack = inputFile[^1]
            .Select(c => c.AsNumber())
            .ToArray();
        
        return (dice, raceTrack);
    }

    private int[] ParseFaces(string faces)
    {
        string stripped = faces.Split('=')[1][1..^1];
        return stripped.Split(',').Select(int.Parse).ToArray();
    }
}