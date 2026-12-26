using everybody_codes.Lib.EC;
using everybody_codes.Lib.General;

namespace everybody_codes.Story02.Quest02;

public class Part3() : Solution<RepeatingList<char>>(2,2,3)
{
    protected override string Solve()
    {
        if (Input is null)
            throw new ArgumentException("Input not assigned before execution");
        
        int complete = Input.Count;
        
        char bolt = 'R';
        int boltCount = 0;
        while (Input.Count > 0)
        {
            boltCount++;
            if (Input[0] == bolt && Input.Count.DivisibleBy(2))
                Input.RemoveAt(Input.Count / 2);
            Input.RemoveAt(0);
            bolt = Next(bolt);
            
            if (boltCount.DivisibleBy(10000))
            {
                float fraction = 100 - (Input.Count / (float)complete) * 100;
                //Console.WriteLine($"bolts: {boltCount.ToString().PadLeft(8, ' ')} | {Math.Round(fraction, 2)}%");
            }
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

    protected override RepeatingList<char> ParseInput(List<string> inputFile)
    {
        string[] parts = inputFile[0].Split(';');
        int repeat = parts.Length == 1 ? 100000 : int.Parse(parts[0]);
        string balloons = parts[^1];
        
        return new RepeatingList<char>(balloons.ToCharArray(), repeat);
    }
}