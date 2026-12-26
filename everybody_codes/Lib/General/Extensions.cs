namespace everybody_codes.Lib.General;

public static class Extensions
{
    public static string Repeat(this string s, int repeat) => string.Concat(Enumerable.Repeat(s, repeat));
    public static bool DivisibleBy(this int num, int mod) => num % mod == 0;
}