using System.Diagnostics;

namespace everybody_codes.Lib.EC;

public abstract class Solution<T>(int story, int quest, int part)
{
    protected T? Input;
    protected abstract string Solve();
    protected abstract T ParseInput(List<string> inputFile);

    public void Test()
    {
        Console.WriteLine(Title(true));
        
        Stopwatch sw = Stopwatch.StartNew();
        bool anyTestCompleted = false;
        int i = 0;
        while (TryReadFile(TestFilePath(++i)))
        {
            anyTestCompleted = true;
            Console.WriteLine(TestTitle(i));
            
            sw.Restart();
            string solution = Solve();
            sw.Stop();
            Console.WriteLine($"Solution: {solution}\nBenchmark: {TimeElapsed(sw.Elapsed)}\n");
        }

        Console.WriteLine(anyTestCompleted ? "Run completed!\n" : "Run failed! No test files found!\n");
    }

    public void Test(int test)
    {
        Console.WriteLine(Title(true));
        
        if (TryReadFile(TestFilePath(test)))
        {
            Stopwatch sw = Stopwatch.StartNew();
            string solution = Solve();
            sw.Stop();
            Console.WriteLine($"Run completed!\nSolution: {solution}\nBenchmark: {TimeElapsed(sw.Elapsed)}\n");
        }
        else
            Console.WriteLine("Run failed! File not found.");
    }

    public void Complete()
    {
        Console.WriteLine(Title(false));
        
        if (TryReadFile(InputFilePath))
        {
            Stopwatch sw = Stopwatch.StartNew();
            string solution = Solve();
            sw.Stop();
            Console.WriteLine($"Run completed!\nSolution: {solution}\nBenchmark: {TimeElapsed(sw.Elapsed)}\n");
        }
        else
            Console.WriteLine("Run failed! File not found.");
    }

    private bool TryReadFile(string path)
    {
        if (File.Exists(path))
        {
            List<string> result = File.ReadAllLines(path).ToList();
            Input = ParseInput(result);
            return true;
        }
        return false;
    }

    private string StoryPath => $"Story{story.ToString().PadLeft(2, '0')}";
    private string QuestPath => $"Quest{quest.ToString().PadLeft(2, '0')}";
    private string PartPath => $"Part{part.ToString().PadLeft(2, '0')}";
    private string InputFilePath => Path.Combine(StoryPath, QuestPath, "Input", PartPath, "Input.txt");
    private string TestFilePath(int test) =>
        Path.Combine(StoryPath, QuestPath, "Input", PartPath, $"Test{test.ToString().PadLeft(2, '0')}.txt");
    private string Title(bool test) => $"--- Story {story} Quest {quest} Part {part} - {(test ? "Test" : "Complete")} ---";
    private string TestTitle(int test) => $"TEST {test.ToString().PadLeft(2, '0')}:";
    private string TimeElapsed(TimeSpan elapsed) => $"{((int)elapsed.TotalMinutes).ToString().PadLeft(2, '0')}" +
                                                    $":{elapsed.Seconds.ToString().PadLeft(2, '0')}" +
                                                    $":{elapsed.Milliseconds.ToString().PadLeft(3, '0')}";
}

public abstract class Solution(int story, int quest, int part) : Solution<string[]>(story, quest, part)
{
    protected override string[] ParseInput(List<string> inputFile) => inputFile.ToArray();
}