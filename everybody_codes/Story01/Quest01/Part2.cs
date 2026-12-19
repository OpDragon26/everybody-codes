using everybody_codes.Lib.EC;

namespace everybody_codes.Story01.Quest01;

public class Part2() : Solution<(ulong A, ulong B, ulong C, ulong X, ulong Y, ulong Z, ulong M)[]>(1,1,2)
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
    
    private static ulong Eni(ulong n, ulong exp, ulong mod)
    {
        string result = "0";
        for (ulong i = 0; i < Math.Min(exp, 5); i++)
            result += Exp(n, exp - i, mod).ToString();
        return ulong.Parse(result);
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