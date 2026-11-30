using System;

namespace AdventOfCode;

public static class Helpers
{
    public static string FileNameBuilder(Type type, bool isSample)
    {
        string day = type.Name.ToLower();
        string fileName = isSample ? $"{day}_sample.txt" : $"{day}.txt";
        return fileName;
    }
}
