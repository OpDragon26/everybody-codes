using System.Collections;
using everybody_codes.Lib.EC;
using everybody_codes.Lib.General;

namespace everybody_codes.Story02.Quest02;

public class Part1() : Solution<Queue<char>>(2,2,1)
{
    protected override string Solve()
    {
        if (Input is null)
            throw new ArgumentException("Input not assigned before execution");
        
        char bolt = 'R';
        int boltCount = 1;
        while (Input.Count > 0)
        {
            char balloon = Input.Dequeue();
            //Console.WriteLine($"Bolt: {bolt} Balloon: {balloon} {(balloon != bolt ? "Next bolt" : "")}");
            if (balloon != bolt)
            {
                bolt = Next(bolt);
                if (Input.Count != 0)
                    boltCount++;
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

    protected override Queue<char> ParseInput(List<string> inputFile)
    {
        return new Queue<char>(inputFile[0]);
    }
}