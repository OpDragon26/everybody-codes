using everybody_codes.Lib.General;
using everybody_codes.Story02.Quest03;

Part1 part1 = new Part1();
part1.Test();
part1.Complete();

Part2 part2 = new Part2();
part2.Test();
part2.Complete();

//Part3 part3 = new Part3();
//part3.Test();
//part3.Complete();

//Console.WriteLine(string.Join('\n', Combinations.DistinctSourceCombinations([[1, 2, 3], [4, 5], [6, 7, 8]], c => c.All(x => x % 2 == 0)).Select(x => string.Join(' ', x))));