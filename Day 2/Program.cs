using System;

namespace Program;

class Program
{
    private static readonly char[] stations = new char[] { 'r', 'o', 'y', 'g' , 'b', 'v'};
    
    static void Main()
    {
        Console.WriteLine("Part one:");
        string input = File.ReadAllText("input.txt");
        FindTraveledSpaces(input);
        
        Console.WriteLine("\n\nPart two:");

        Dictionary<char, int> counts = new();
        foreach (char c in input)
        {
            if (counts.ContainsKey(c))
                counts[c]++;
            else
                counts.Add(c, 1);
        }

        string new_input = "";

        try
        {
            for (int i = 0; i < counts['r']; i++)
                new_input += "r";
        } catch { }

        try
        {
            for (int i = 0; i < counts['v']; i++)
                new_input += "v";
        } catch { }
        
        try
        {
            for (int i = 0; i < counts['b']; i++)
                new_input += "b";
        } catch { }
        
        try
        {
            for (int i = 0; i < counts['g']; i++)
                new_input += "g";
        } catch { }
        
        try
        {
            for (int i = 0; i < counts['y']; i++)
                new_input += "y";
        } catch { }
        
        try
        {
            for (int i = 0; i < counts['o']; i++)
                new_input += "o";
        } catch { }
        
        FindTraveledSpaces(new_input);
    }

    
    static void FindTraveledSpaces(string input)
    {
        char currentStation = 'r';
        int traveled = 0;
        
        foreach (char c in input)
        {
            int index;

            switch (currentStation)
            {
                case 'r': index = 0; break;
                case 'o': index = 1; break;
                case 'y': index = 2; break;
                case 'g': index = 3; break;
                case 'b': index = 4; break;
                case 'v': index = 5; break;
                default : throw new Exception("Invalid stations");
            }
            
            do
            {
                index++;
                if (index == 6) index = 0;
                traveled++;
                currentStation = stations[index];
            } while (currentStation != c);
            
        }
        
        Console.WriteLine("Result: " + traveled);
    }
}