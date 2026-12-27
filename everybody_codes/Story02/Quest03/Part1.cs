using everybody_codes.Lib.EC;

namespace everybody_codes.Story02.Quest03;

public class Part1() : Solution<Die[]>(2,3,1)
{
    protected override string Solve()
    {
        if (Input is null)
            throw new ArgumentException("Input not assigned before execution");

        long total = 0;

        while (total < 10000)
            foreach (Die die in Input)
                total += die.RollNext();
        
        return RollCount().ToString();
    }

    private long RollCount() => Input!.Max(d => d.RollNumber);

    protected override Die[] ParseInput(List<string> inputFile)
    {
        return inputFile.Select(line =>
        {
            string[] parts = line.Split(": ");
            int index = int.Parse(parts[0]);

            string[] data = parts[1].Split();
            int[] faces = ParseFaces(data[0]);
            int seed = int.Parse(data[1].Split('=')[1]);
            
            return new Die(index, faces, seed);
        }).ToArray();
    }

    private int[] ParseFaces(string faces)
    {
        string stripped = faces.Split('=')[1][1..^1];
        return stripped.Split(',').Select(int.Parse).ToArray();
    }
}