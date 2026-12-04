using System;
using System.Runtime.Intrinsics.Arm;

namespace Program;

class Program
{
    static void Main()
    {
        List<string> input = File.ReadAllLines("input.txt").ToList();
        char[] colors = new char[] {'r', 'o', 'y', 'g', 'b', 'v'};
        int instructions = 0;
        
        foreach (string line in input)
        {
            for (int periodLength = 1; periodLength <= line.Length; periodLength++)
            {
                bool valid = true;

                char[] pattern = Enumerable.Repeat('?', periodLength).ToArray();
                
                for (int i = 0; i < line.Length; i++)
                {
                    int index = i % periodLength;

                    if (line[i] == '?')
                        continue;

                    if (pattern[index] == '?')
                        pattern[index] = line[i];
                    else if (pattern[index] != line[i])
                    {
                        valid = false;
                        break;
                    } 
                }

                if (valid)
                {
                    instructions += periodLength;
                    break;
                }
            }
        }
        
        Console.WriteLine("Part one:\nInstructions: " + instructions);


        instructions = 0;
        string newInput = "";
        input.ForEach(line => newInput += line);
        
        for (int periodLength = 1; periodLength <= newInput.Length; periodLength++)
        {
            bool valid = true;

            char[] pattern = Enumerable.Repeat('?', periodLength).ToArray();
                
            for (int i = 0; i < newInput.Length; i++)
            {
                int index = i % periodLength;

                if (newInput[i] == '?')
                    continue;

                if (pattern[index] == '?')
                    pattern[index] = newInput[i];
                else if (pattern[index] != newInput[i])
                {
                    valid = false;
                    break;
                } 
            }

            if (valid)
            {
                instructions += periodLength;
                break;
            }
        }
        
        Console.WriteLine("\nPart two:\nInstructions: " + instructions);
    }
}