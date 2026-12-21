using everybody_codes.Lib.EC;

namespace everybody_codes.Story01.Quest03;

public class Part2() : Solution<(int x, int y)[]>(1, 3, 2)
{
    protected override string Solve()
    {
        if (Input == null)
            throw new ArgumentException("Input not assigned before execution");

        (int x, int y) outerSnail = Input.MaxBy(Circumference);
        int outerCircumference = Circumference(outerSnail);
        
        int days = outerCircumference - outerSnail.x;
        
        while (Input.Select(snail => PosAfterDays(snail, days)).Any(snail => snail.y != 1))
            days += outerCircumference;
        
        return days.ToString();
    }

    private (int x, int y) PosAfterDays((int x, int y) pos, int days)
    {
        int circumference = Circumference(pos);
        int startDistance = pos.x - 1;
            
        int endDistance = (startDistance + days) % circumference;
        return (endDistance + 1, circumference - endDistance);
    }

    private int Circumference((int x, int y) pos)
    {
        return pos.x + pos.y - 1;
    }

    protected override (int x, int y)[] ParseInput(List<string> inputFile)
    {
        return inputFile
            .Select(ParseCoordinate)
            .ToArray();
    }

    private (int x, int y) ParseCoordinate(string line)
    {
        string[] data = line.Split();
        int x = int.Parse(data[0].Split('=')[1]);
        int y = int.Parse(data[1].Split('=')[1]);
        return (x, y);
    }
}