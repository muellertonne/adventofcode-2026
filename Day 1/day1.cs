using System.Net.Http;

namespace program;

static class Program
{
    static void Main()
    {
        List<int> input = new();
        
        foreach (string element in File.ReadAllLines("input.txt").ToList())
            input.Add(int.Parse(element));
        
        Dictionary<int, int> counts = new();

        foreach (int number in input)
        {
            if (counts.ContainsKey(number)) 
                counts[number]++;
            else 
                counts.Add(number, 1);
        }

        counts = counts.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);

        Console.WriteLine("3 most common:");
        
        for (int i = 0; i < 3; i++)
            Console.WriteLine($"{counts.ElementAt(i).Key}: {counts.ElementAt(i).Value}");
        
        Console.WriteLine();
        
        int result = counts.ElementAt(0).Key * counts.ElementAt(1).Key * counts.ElementAt(2).Key;
        
        Console.WriteLine("Result: " + result + "\n\n");
        
        counts = counts.OrderBy(x => x.Value).ToDictionary(x => x.Key, x => x.Value);
        
        Console.WriteLine("3 least common:");
        
        for (int i = 0; i < 3; i++)
            Console.WriteLine($"{counts.ElementAt(i).Key}: {counts.ElementAt(i).Value}");
        
        Console.WriteLine();
        
        result = counts.ElementAt(0).Key * counts.ElementAt(1).Key * counts.ElementAt(2).Key;
        
        Console.WriteLine("Result: " + result);
    }
} 