using everybody_codes.Lib.EC;
using everybody_codes.Lib.General;

namespace everybody_codes.Story02.Quest02;

public class Part2() : Solution<List<char>>(2,2,2)
{
    protected override string Solve()
    {
        if (Input is null)
            throw new ArgumentException("Input not assigned before execution");
        
        char bolt = 'R';
        int boltCount = 0;
        while (Input.Count > 0)
        {
            boltCount++;
            if (Input[0] == bolt && Input.Count.DivisibleBy(2))
                Input.RemoveAt(Input.Count / 2);
            Input.RemoveAt(0);
            bolt = Next(bolt);
        }
        
        return boltCount.ToString();
    }
    
    private char Next(char current)
    {
        return current switch
        {
            'R' => 'G',
            'G' => 'B',
            'B' => 'R',
            _ => throw new ArgumentOutOfRangeException($"unkown current: {current}. Must be R, G or B")
        };
    }

    protected override List<char> ParseInput(List<string> inputFile)
    {
        string[] parts = inputFile[0].Split(';');
        int repeat = parts.Length == 1 ? 100 : int.Parse(parts[0]);
        string balloons = parts[^1];

        return new List<char>(balloons.Repeat(repeat));
    }
}