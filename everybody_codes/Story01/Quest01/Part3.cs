using everybody_codes.Lib.EC;

namespace everybody_codes.Story01.Quest01;

public class Part3() : Solution<(ulong A, ulong B, ulong C, ulong X, ulong Y, ulong Z, ulong M)[]>(1,1,3)
{
    protected override string Solve()
    {
        return Input!
            .Select(t =>
                Eni(t.A, t.X, t.M)
                + Eni(t.B, t.Y, t.M)
                + Eni(t.C, t.Z, t.M))
            .Max()
            .ToString();
    }
    
    private ulong Eni(ulong n, ulong exp, ulong mod)
    {
        HashSet<ulong> found = [];
        List<ulong> remainders = [];

        List<ulong> loop = [];
        uint startIndex = 0;
        
        ulong score = 1;
        for (ulong i = 0; i < exp; i++)
        {
            score = (score * n) % mod;

            //Console.WriteLine($"score = {score}");
            //Console.WriteLine($"remainders = {string.Join(", ", remainders)}");
            
            if (found.Contains(score))
            {
                (loop, startIndex) = CreateLoop(remainders, score);
                break;
            }
            
            remainders.Add(score);
            found.Add(score);
        }

        //Console.WriteLine($"loop: {startIndex} > {string.Join(", ", loop)}");
        
        ulong elementsWithoutStart = exp - startIndex;
        ulong loops = elementsWithoutStart / (uint)loop.Count;
        ulong afterLoop = elementsWithoutStart % (uint)loop.Count;
        
        return remainders[..(int)startIndex].Aggregate(0ul, (a, b) => a + b)
               + loop.Aggregate(0ul, (a, b) => a + b) * loops 
               + loop[..(int)afterLoop].Aggregate(0ul, (a, b) => a + b);
    }

    private static (List<ulong> loop, uint startIndex) CreateLoop(List<ulong> remainders, ulong marker)
    {
        int index = remainders.IndexOf(marker);
        return (remainders[index..], (uint)index);
    }

    private static ulong Exp(ulong n, ulong exp, ulong mod)
    {
        ulong score = 1;
        string steps = Convert.ToString((long)exp, 2);
        foreach (char step in steps)
        {
            score *= score;
            score %= mod;
            if (step == '1')
                score *= n;
            score %= mod;
        }
        return score;
    }
    
    protected override (ulong A, ulong B, ulong C, ulong X, ulong Y, ulong Z, ulong M)[] ParseInput(List<string> inputFile)
    {
        List<(ulong A, ulong B, ulong C, ulong X, ulong Y, ulong Z, ulong M)> parameters = new();
        foreach (string line in inputFile)
        {
            ulong[] data = line.Split().Select(s => ulong.Parse(s.Split('=')[1])).ToArray();
            parameters.Add((data[0], data[1], data[2], data[3], data[4], data[5], data[6]));
        }
        return parameters.ToArray();
    }
}