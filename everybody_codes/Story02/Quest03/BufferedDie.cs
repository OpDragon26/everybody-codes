namespace everybody_codes.Story02.Quest03;

public class BufferedDie(int index, int[] faces, int seed)
{
    public readonly long Index = index;
    public long RollNumber;
    private readonly long Seed = seed;
    private long Pulse = seed;
    private long Current;
    public long Previous { get; private set; }
    public bool PreviousSuccessful;
    private readonly List<long> Buffer = new();

    public long this[int index]
    {
        get
        {
            while (index >= Buffer.Count)
                RollNext();
            return Buffer[index];
        }
    }
    
    private long RollNext()
    {
        RollNumber++;
        long spin = RollNumber * Pulse;
        Current = (((Current + spin) % faces.Length) + faces.Length) % faces.Length;
        
        Pulse += spin;
        Pulse %= Seed;
        Pulse = Pulse + 1 + RollNumber + Seed;

        //Console.WriteLine($"{index}: {Current}");
        Previous = faces[Current];
        Buffer.Add(faces[Current]);
        return faces[Current];
    }

    public void Reset()
    {
        Previous = 0;
        PreviousSuccessful = false;
        RollNumber = 0;
        Current = 0;
        Pulse = seed;
    }
}