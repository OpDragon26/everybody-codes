using everybody_codes.Lib.EC;
using everybody_codes.Lib.General;

namespace everybody_codes.Story02.Quest03;

public class Part2() : Solution<(Die[] dice, int[] raceTrack)>(2,3,2)
{
    private Ordering<Die> Order = new();
    protected override string Solve()
    {
        Dictionary<Die, int> positions = Input.dice.ToDictionary(x => x, x => 0);
        Order = new();

        int i = 0;
        while (Ongoing)
        {
            //Console.WriteLine($"\n {++i}");
            //Console.WriteLine(Order.ToString(die => $"{Order.IndexOf(die) + 1}"));
            foreach (Die die in Input.dice)
            {
                int position = positions[die];
                //Console.WriteLine($"{die.Index} at {position}");
                
                if (position == Input.raceTrack.Length)
                {
                    Order.Add(die);
                    continue;
                }
                
                int result = die.RollNext();
                //Console.WriteLine($"Result: {result}");
                //Console.WriteLine(result == Input.raceTrack[position]);
                if (result == Input.raceTrack[position])
                    positions[die]++;
            }
        }
        
        return Order.ToString(die => die.Index.ToString());
    }

    private bool Ongoing => Order.Count != Input.dice.Length;

    protected override (Die[] dice, int[] raceTrack) ParseInput(List<string> inputFile)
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
        int[] raceTrack = inputFile[^1]
            .Select(c => (int)c.AsNumber())
            .ToArray();
        
        return (dice, raceTrack);
    }

    private int[] ParseFaces(string faces)
    {
        string stripped = faces.Split('=')[1][1..^1];
        return stripped.Split(',').Select(int.Parse).ToArray();
    }
}