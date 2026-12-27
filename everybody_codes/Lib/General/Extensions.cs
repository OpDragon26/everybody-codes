namespace everybody_codes.Lib.General;

public static class Extensions
{
    public static string Repeat(this string s, int repeat) => string.Concat(Enumerable.Repeat(s, repeat));
    public static bool DivisibleBy(this int num, int mod) => num % mod == 0;
    public static byte AsNumber(this char c) => (byte)(c - '0');
    public static (int x, int y) Offset(this (int x, int y) pos, (int x, int y) offset) => (pos.x + offset.x, pos.y + offset.y);
}