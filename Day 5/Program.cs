using System;

namespace Program;

class Program
{
    static void Main()
    {
        List<string> input = File.ReadAllText("input.txt").Split(' ').ToList();
        for (int i = 0; i < input.Count; i++)
        {
            // remove brackets at start and end of each button
            input[i] = input[i].Replace("[", "");
            input[i] = input[i].Replace("]", "");
        }
        

        HashSet<int> foundNumbers = new();
        
        // -1 for do not check (to find numbers that require only one or two button presses)
        for (int button3 = -1; button3 < input.Count; button3++)
        {
            for (int button2 = -1; button2 < input.Count; button2++)
            {
                for (int button1 = 0; button1 < input.Count; button1++)
                {
                    int number = 0;
                    
                    ExecuteOperation(input, button1, ref number);
                    if (button2 != -1)
                        ExecuteOperation(input, button2, ref number);
                    if (button3 != -1)
                        ExecuteOperation(input, button3, ref number);
                    
                    foundNumbers.Add(number);
                }
            }
        }

        int result = 0;
        foreach (int num in foundNumbers)
            result += num;
        
        Console.WriteLine("Part one:\nResult: " + result);

        

        Queue<int> queue = new();
        HashSet<int> visited = new();
        
        queue.Enqueue(0);
        visited.Add(0);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            for (int button = 0; button < input.Count; button++)
            {
                int next = current;
                
                ExecuteOperation(input, button, ref next);
                
                if (next < 10000 && visited.Add(next)) 
                    queue.Enqueue(next);
            }
        }
 
        result = 0;
        foreach (int num in visited)
            result += num;
        
        Console.WriteLine("\nPart two:\nResult: " + result);
    }


    static void ExecuteOperation(List<string> input, int button, ref int number)
    {
        Operation op = GetOperation(input[button]);
        switch (op)
        {
            case Operation.Append:
                if (number == 0)
                    number = GetNumber(input[button], Operation.Append);
                else
                    number = GetNumber(number.ToString() + input[button], Operation.Append);
                break;
                        
            case Operation.Multiply:
                number *= GetNumber(input[button], Operation.Multiply);
                break;
                        
            case Operation.Divide:
                number /= GetNumber(input[button], Operation.Divide);
                break;
                        
            case Operation.Replace:
                number = int.Parse(number
                    .ToString()
                    .Replace(input[button][0], input[button][3]));
                break;
                        
            case Operation.Oct:
                number = int.Parse(Convert.ToString(number, 8));
                break;
                        
            case Operation.Backspace:
                if (number < 10)
                    number = 0;
                else
                    number = int.Parse(number.ToString().Remove(number.ToString().Length - 1));
                break;
        }
    }

    static Operation GetOperation(string button)
    {
        if (button.Contains('*')) return Operation.Multiply; 
        if (button.Contains('/')) return Operation.Divide; 
        if (button.Contains('>')) return Operation.Replace; 
        if (button == "oct") return Operation.Oct; 
        if (button == "bksp") return Operation.Backspace;
        if (int.TryParse(button, out int _)) return Operation.Append;
        
        throw new ArgumentException($"Unknown operation: {button}");
    }

    static int GetNumber(string button, Operation op)
    {
        switch (op)
        {
            case Operation.Append:
                return int.Parse(button);
            
            case Operation.Multiply:
                button = button.Replace("*", "");
                return int.Parse(button);
            
            case Operation.Divide:
                button = button.Replace("/", "");
                return int.Parse(button);
            
            default:
                return 0;
        }
    }
}

enum Operation
{
    Append,
    Multiply,
    Divide,
    Replace,
    Oct,
    Backspace
}