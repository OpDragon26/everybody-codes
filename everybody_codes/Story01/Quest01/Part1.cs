using everybody_codes.Lib.EC;

namespace everybody_codes.Story01.Quest01;

public class Part1() : Solution<(ulong A, ulong B, ulong C, ulong X, ulong Y, ulong Z, ulong M)[]>(1,1,1)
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

    private ulong Eni(ulong N, ulong Exp, ulong Mod)
    {
        Stack<string> remainders = new Stack<string>();

        ulong score = 1;
        for (ulong i = 0; i < Exp; i++)
        {
            score = (score * N) % Mod;
            remainders.Push(score.ToString());
        }

        string result = "";
        while (remainders.Count > 0)
            result += remainders.Pop();
        return ulong.Parse(result);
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