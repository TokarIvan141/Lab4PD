using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab4PD;

public static class Program
{
    public static void Main()
    {
        var numbers = new List<int> { 1, 5, 8, 12, 3, 19, 8, 20 };
        var doubles = new List<double> { 1.5, 2.5, 3.5, 4.5 };
        var strings = new List<string> { "Apple", "banana", "", "Cherry", "Date" };
        var wordsStrings = new List<string> { "Apple", "Banana", "Cherry" };
        var sentence = "Hello   world from  LINQ";
        int factorialTarget = 5;

        var oddNumbers = LinqTasks.FilterOddNumbers(numbers);
        Console.WriteLine($"1: {string.Join(", ", oddNumbers)}");

        var average = LinqTasks.CalculateAverage(doubles);
        Console.WriteLine($"2: {average}");

        var sortedStrings = LinqTasks.SortAlphabetically(strings);
        Console.WriteLine($"3: {string.Join(", ", sortedStrings)}");

        var sumOfEvens = LinqTasks.SumEvenNumbers(numbers);
        Console.WriteLine($"4: {sumOfEvens}");

        var factorial = LinqTasks.CalculateFactorial(factorialTarget);
        Console.WriteLine($"5: {factorial}");

        var (sum, product) = LinqTasks.CalculateSumAndProduct(numbers);
        Console.WriteLine($"6: Sum = {sum}, Product = {product}");

        var squares = LinqTasks.CalculateSquares(numbers);
        Console.WriteLine($"7: {string.Join(", ", squares)}");

        var sortedByLength = LinqTasks.SortByLength(strings);
        Console.WriteLine($"8: {string.Join(", ", sortedByLength)}");

        var wordCount = LinqTasks.CountWords(sentence);
        Console.WriteLine($"9: {wordCount}");

        var firstNonEmpty = LinqTasks.FindFirstNonEmpty(strings);
        Console.WriteLine($"10: {firstNonEmpty}");

        var allCapitalized = LinqTasks.CheckAllStartWithCapital(wordsStrings);
        Console.WriteLine($"11: {allCapitalized}");

        var secondLargest = LinqTasks.FindSecondLargest(numbers);
        Console.WriteLine($"12: {secondLargest}");

        var largestEven = LinqTasks.FindLargestEven(numbers);
        Console.WriteLine($"13: {largestEven}");
    }
}

public static class LinqTasks
{
    public static IEnumerable<int> FilterOddNumbers(IEnumerable<int> list) =>
        list.Where(x => x % 2 != 0);

    public static double CalculateAverage(IEnumerable<double> list) =>
        list.Average();

    public static IEnumerable<string> SortAlphabetically(IEnumerable<string> list) =>
        list.OrderBy(x => x);

    public static int SumEvenNumbers(IEnumerable<int> list) =>
        list.Where(x => x % 2 == 0).Sum();

    public static long CalculateFactorial(int n) =>
        n == 0 ? 1 : Enumerable.Range(1, n).Aggregate(1L, (acc, val) => acc * val);

    public static (int Sum, long Product) CalculateSumAndProduct(IEnumerable<int> list) =>
        (list.Sum(), list.Aggregate(1L, (acc, val) => acc * val));

    public static IEnumerable<int> CalculateSquares(IEnumerable<int> list) =>
        list.Select(x => x * x);

    public static IEnumerable<string> SortByLength(IEnumerable<string> list) =>
        list.OrderBy(x => x.Length);

    public static int CountWords(string sentence) =>
        sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries).Count(w => !string.IsNullOrWhiteSpace(w));

    public static string? FindFirstNonEmpty(IEnumerable<string> list) =>
        list.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));

    public static bool CheckAllStartWithCapital(IEnumerable<string> list) =>
        list.Where(x => !string.IsNullOrWhiteSpace(x)).All(x => char.IsUpper(x[0]));

    public static int FindSecondLargest(IEnumerable<int> list) =>
        list.OrderByDescending(x => x).Distinct().Skip(1).First();

    public static int FindLargestEven(IEnumerable<int> list) =>
        list.Where(x => x % 2 == 0).Max();
}