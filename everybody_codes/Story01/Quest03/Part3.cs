using everybody_codes.Lib.EC;

namespace everybody_codes.Story01.Quest03;

public class Part3() : Solution<(ulong x, ulong y)[]>(1,3,3)
{
    protected override string Solve()
    {
        if (Input == null)
            throw new ArgumentException("Input not assigned before execution");

        (ulong x, ulong y) outerSnail = Input.MaxBy(Circumference);
        ulong outerCircumference = Circumference(outerSnail);
        ulong stepSize = outerCircumference;
        
        ulong days = outerCircumference - outerSnail.x;

        (ulong x, ulong y)[] Snails = Input.Select(snail => PosAfterDays(snail, days)).ToArray();
        while (Snails.Any(snail => snail.y != 1))
        {
            foreach ((ulong x, ulong y) snail in Snails.Where(snail => snail.y == 1)) // snails at the golden line
                stepSize = BothReachAround(stepSize, Circumference(snail));

            //Console.WriteLine($"{days} | {stepSize}");
            
            days += stepSize;
            Snails = Input.Select(snail => PosAfterDays(snail, days)).ToArray();
        }
        
        return days.ToString();
    }

    // Given that both snails are at the golden line, when will both reach the golden line again
    private ulong BothReachAround(ulong circumference1, ulong circumference2)
    {
        ulong[] SharedDivisors = this.SharedDivisors(circumference1, circumference2);
        ulong smaller = Math.Min(circumference1, circumference2);
        ulong larger = Math.Max(circumference1, circumference2);
        foreach (ulong divisor in SharedDivisors)
            smaller /= divisor;
        return smaller * larger;
    }

    private ulong[] SharedDivisors(ulong a, ulong b)
    {
        ulong l = Math.Min(a, b);
        List<ulong> divisors = new();

        for (ulong candidate = 1; candidate <= l; candidate++)
            if (a % candidate == 0 && b % candidate == 0)
                divisors.Add(candidate);
        
        return divisors.ToArray();
    }

    private (ulong x, ulong y) PosAfterDays((ulong x, ulong y) pos, ulong days)
    {
        ulong circumference = Circumference(pos);
        ulong startDistance = pos.x - 1;
            
        ulong endDistance = (startDistance + days) % circumference;
        return (endDistance + 1, circumference - endDistance);
    }

    private ulong Circumference((ulong x, ulong y) pos)
    {
        return pos.x + pos.y - 1;
    }

    protected override (ulong x, ulong y)[] ParseInput(List<string> inputFile)
    {
        return inputFile
            .Select(ParseCoordinate)
            .ToArray();
    }

    private (ulong x, ulong y) ParseCoordinate(string line)
    {
        string[] data = line.Split();
        ulong x = ulong.Parse(data[0].Split('=')[1]);
        ulong y = ulong.Parse(data[1].Split('=')[1]);
        return (x, y);
    }
}