using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public static class StringExtensions
{
    public static bool IsPalindrome(this string s)
    {
        if (string.IsNullOrEmpty(s)) return true;
        int l = 0, r = s.Length - 1;
        while (l < r)
        {
            while (l < r && !char.IsLetterOrDigit(s[l])) l++;
            while (l < r && !char.IsLetterOrDigit(s[r])) r--;
            if (char.ToLowerInvariant(s[l]) != char.ToLowerInvariant(s[r])) return false;
            l++; r--;
        }
        return true;
    }

    public static int WordCount(this string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return 0;
        return s.Split(new[] { ' ', '.', ',', '!', '?', ';', ':', '-', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static string ReverseString(this string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        char[] chars = s.ToCharArray();
        for (int i = 0, j = chars.Length - 1; i < j; i++, j--)
            (chars[i], chars[j]) = (chars[j], chars[i]);
        return new string(chars);
    }
}

[TaskInfo(16)]
public sealed class Task16_StringExtensions : ITask
{
    public string Title => "Методы расширения для string";
    public string Description => "Extension-методы: IsPalindrome, WordCount, ReverseString.";
    public string[] Requirements => new[]
    {
        "Статический класс StringExtensions",
        "public static с this string",
        "Продемонстрировать на 2–3 строках"
    };

    public void Run()
    {
        string[] samples = { "А роза упала на лапу Азора", "hello world", "abc" };
        foreach (string s in samples)
            Console.WriteLine($"'{s}': palindrome={s.IsPalindrome()}, words={s.WordCount()}, reverse='{s.ReverseString()}'");
    }
}
