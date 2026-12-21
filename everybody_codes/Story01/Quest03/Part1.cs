using everybody_codes.Lib.EC;

namespace everybody_codes.Story01.Quest03;

public class Part1() : Solution<(int x, int y)[]>(1,3,1)
{
    protected override string Solve()
    {
        int sum = 0;
        int days = 100;
        
        foreach ((int x, int y) startPos in Input!)
        {
            int circumference = startPos.x + startPos.y - 1;
            int startDistance = startPos.x - 1;
            
            int endDistance = (startDistance + days) % circumference;
            (int x, int y) endPos = (endDistance + 1, circumference - endDistance);
            sum += SnailFormula(endPos);
        }
        
        return sum.ToString();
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

    private int SnailFormula((int x, int y) pos)
    {
        return pos.x + pos.y * 100;
    }
}