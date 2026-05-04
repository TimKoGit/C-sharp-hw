using System;
using System.Collections.Generic;

public static class CollectionUtils
{
    public static List<T> Distinct<T>(List<T> source)
    {
        var distinctList = new List<T>();
        var elements = new HashSet<T>();

        foreach (var item in source)
        {
            if (elements.Contains(item))
            {
                continue;
            }
            distinctList.Add(item);
            elements.Add(item);
        }

        return distinctList;
    }

    public static Dictionary<TKey, List<TValue>> GroupBy<TValue, TKey>(
        List<TValue> source,
        Func<TValue, TKey> keySelector) where TKey : notnull
    {
        var grouped = new Dictionary<TKey, List<TValue>>();

        foreach (var item in source)
        {
            TKey key = keySelector(item);

            if (!grouped.ContainsKey(key))
            {
                grouped[key] = new List<TValue>();
            }

            grouped[key].Add(item);
        }

        return grouped;
    }

    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver) where TKey : notnull
    {
        var merged = new Dictionary<TKey, TValue>();

        foreach (var pair in first)
        {
            merged[pair.Key] = pair.Value;
        }

        foreach (var pair in second)
        {
            if (first.ContainsKey(pair.Key))
            {
                merged[pair.Key] = conflictResolver(first[pair.Key], pair.Value);
            }
            else
            {
                merged[pair.Key] = pair.Value;
            }
        }

        return merged;
    }

    public static T MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        if (source == null)
            throw new InvalidOperationException("Collection is empty");

        if (source.Count == 0)
            return default;

        var maxIndex = 0;
        TKey maxValue = selector(source[maxIndex]);

        for (int i = 1; i < source.Count; i++)
        {
            TKey currentValue = selector(source[i]);
            if (currentValue.CompareTo(maxValue) > 0)
            {
                maxValue = currentValue;
                maxIndex = i;
            }
        }

        return source[maxIndex];
    }
}


public class Product
{
    public string Name { get; init; } = "";
    public int Price { get; init; }
}

class Program
{
    static void Main(string[] args)
    {
        //Distinct check
        var numbers = new List<int> { 1, 2, 1, 3, 1, 2, 1 };
        var uniqueNumbers = CollectionUtils.Distinct(numbers);
        Console.WriteLine(string.Join(", ", uniqueNumbers));

        var words = new List<string> { "a", "b", "a", "c", "a", "b", "a" };
        var uniqueWords = CollectionUtils.Distinct(words);
        Console.WriteLine("Distinct check:");
        Console.WriteLine(string.Join(", ", uniqueWords));

        //GroupBy check
        var wordsToGroup = new List<string> { "first", "second", "third", "fourth", "fifth" };
        var grouped = CollectionUtils.GroupBy(wordsToGroup, w => w.Length);
        Console.WriteLine("GroupBy check:");
        foreach (var group in grouped)
        {
            Console.WriteLine($"{group.Key}: {string.Join(", ", group.Value)}");
        }

        //Merge check
        var dict1 = new Dictionary<string, int>
        {
            ["first"] = 2,
            ["second"] = 3
        };
        var dict2 = new Dictionary<string, int>
        {
            ["second"] = 4,
            ["third"] = 5
        };
        var merged = CollectionUtils.Merge(dict1, dict2, (a, b) => a + b);
        Console.WriteLine("Merge check:");
        foreach (var pair in merged)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        //MaxBy check
        var products = new List<Product>
        {
            new Product { Name = "first", Price = 2 },
            new Product { Name = "second", Price = 3 },
            new Product { Name = "third", Price = 1 }
        };
        var mostExpensive = CollectionUtils.MaxBy(products, p => p.Price);
        Console.WriteLine("MaxBy check:");
        Console.WriteLine(mostExpensive.Name);

    }
}
