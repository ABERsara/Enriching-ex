using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<double> numbers = GetNumbersFromUser();
        if (numbers.Count > 0)
        {
            PrintStatistics(numbers);
        }
        else
        {
            Console.WriteLine("לא הוזנו מספרים.");
        }
    }

    // תרגיל 1
    static long GetNumLength(long n)
    {
        return (long)Math.Floor(Math.Log10(n)) + 1;
    }

    // תרגיל 2
    static bool IsSortedPalindrome(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;

        return IsPalindrome(text) && IsNonDecreasingUpToMiddle(text);
    }

    static bool IsPalindrome(string s)
    {
        int left = 0, right = s.Length - 1;
        while (left < right)
        {
            if (s[left] != s[right]) return false;
            left++; right--;
        }
        return true;
    }

    static bool IsNonDecreasingUpToMiddle(string s)
    {
        int mid = s.Length / 2;
        for (int i = 0; i < mid; i++)
        {
            if (s[i] > s[i + 1]) return false;
        }
        return true;
    }

    // תרגיל 3
    static List<double> GetNumbersFromUser()
    {
        List<double> numbers = new List<double>();
        double input;

        Console.WriteLine("הכנס מספרים (הקלד -1 כדי לסיים):");

        while (true)
        {
            Console.Write("הכנס מספר: ");
            if (double.TryParse(Console.ReadLine(), out input))
            {
                if (input == -1)
                    break;

                numbers.Add(input);
            }
            else
            {
                Console.WriteLine("קלט לא חוקי, נסה שוב.");
            }
        }

        return numbers;
    }

    static void PrintStatistics(List<double> numbers)
    {
        double average = numbers.Average();
        int positiveCount = numbers.Count(n => n > 0);
        numbers.Sort();

        Console.WriteLine($"\nממוצע: {average}");
        Console.WriteLine($"כמות מספרים חיוביים: {positiveCount}");
        Console.WriteLine("מספרים ממויינים:");
        foreach (var num in numbers)
        {
            Console.WriteLine(num);
        }
    }
}
