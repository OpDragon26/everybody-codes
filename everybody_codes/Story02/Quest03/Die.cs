namespace everybody_codes.Story02.Quest03;

public class Die(int index, int[] faces, int seed)
{
    public readonly long Index = index;
    public long RollNumber;
    private readonly long Seed = seed;
    private long Pulse = seed;
    private long Current;
    public long Previous { get; private set; }
    public bool PreviousSuccessful;

    public long RollNext()
    {
        RollNumber++;
        long spin = RollNumber * Pulse;
        Current = (((Current + spin) % faces.Length) + faces.Length) % faces.Length;
        
        Pulse += spin;
        Pulse %= Seed;
        Pulse = Pulse + 1 + RollNumber + Seed;

        //Console.WriteLine($"{index}: {Current}");
        Previous = faces[Current];
        return faces[Current];
    }
}