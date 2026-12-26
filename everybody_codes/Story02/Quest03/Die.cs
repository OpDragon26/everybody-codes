namespace everybody_codes.Story02.Quest03;

public class Die(int index, int[] faces, int seed)
{
    public int Index = index;
    public int RollNumber;
    private readonly int Seed = seed;
    private int Pulse = seed;
    private int Current;

    public int RollNext()
    {
        RollNumber++;
        int spin = RollNumber * Pulse;
        Current = (((Current + spin) % faces.Length) + faces.Length) % faces.Length;
        
        Pulse += spin;
        Pulse %= Seed;
        Pulse = Pulse + 1 + RollNumber + Seed;

        //Console.WriteLine($"{index}: {Current}");
        return faces[Current];
    }
}