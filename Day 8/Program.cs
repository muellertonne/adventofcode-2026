using System;

namespace Program;

class Program
{
    static void Main()
    {
        List<string> input = File.ReadAllLines("input.txt").ToList();

        string seed = input[0].Split(' ')[1];
        long start = long.Parse(input[1].Split(' ')[2]);
        int length = int.Parse(input[2].Split(' ')[2]);


        string password = "";
        for (long i = start - 1; i < start - 1 + length; i++)
            password += GetChar(i, seed);
        
        Console.WriteLine("Part one:\nResult: " + password);
        

        start += 100000000000000L;
        password = "";
        
        for (long i = start - 1; i < start - 1 + length; i++)
            password += GetChar(i, seed);
        
        Console.WriteLine("Part two:\nResult: " + password);
    }
    

    static char GetChar(long position, string seed)
    {
        long n = seed.Length;

        while (position >= n)
        {
            long low = 0;
            long high = 1;

            while (n + high * (high + 1) / 2 <= position)
                high *= 2;

            while (low < high)
            {
                long mid = low + (high - low + 1) / 2;

                if (n + mid * (mid + 1) / 2 <= position)
                    low = mid;
                else high = mid - 1;
            }

            long k = low;

            long offset = position - (n + k * (k + 1) / 2);

            position = 2 * k - offset;
        }

        return seed[(int)position];
    }
}