using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Program;
    
class Program
{
    static void Main()
    {
        List<string> input = File.ReadAllLines("input.txt").ToList();
        int squares = 0;

        Parallel.For(0, 141, space =>
        {
            for (int rowIndex = 0; rowIndex < input.Count; rowIndex++)
            {
                for (int colIndex = 0; colIndex < input[rowIndex].Length; colIndex++) 
                {
                    try
                    {
                        if (input[rowIndex][colIndex] == '#' &&                         // Top Left
                            input[rowIndex][colIndex + space + 1] == '#' &&             // Top Right
                            input[rowIndex + space + 1][colIndex] == '#' &&             // Bottom Left
                            input[rowIndex + space + 1][colIndex + space + 1] == '#')   // Bottom Right
                        {
                            // Console.WriteLine($"Found square: Space: {space}, Row: {rowIndex}, Col: {colIndex}");
                            Interlocked.Increment(ref squares);
                        }
                    } // Catch indexes over maximum index (caused by space variable)
                    catch (IndexOutOfRangeException)    { }
                    catch (ArgumentOutOfRangeException) { }
                }
            }
        });
        
        Console.WriteLine($"Part One:\nSquares: {squares}");

        ConcurrentDictionary<string, byte> foundSquares = new();
        
        squares = 0;
        Parallel.For(-140, 140, dr =>
        {
            for (int dc = -140; dc <= 140; dc++)
            {
                for (int rowIndex = 0; rowIndex < input.Count; rowIndex++)
                {
                    for (int colIndex = 0; colIndex < input[rowIndex].Length; colIndex++)
                    {
                        if (dr == 0 && dc == 0) continue;
                        
                        try
                        {
                            if (input[rowIndex][colIndex] == '#' &&
                                input[rowIndex + dr][colIndex + dc] == '#' &&
                                input[rowIndex - dc][colIndex + dr] == '#' &&
                                input[rowIndex + dr - dc][colIndex + dc + dr] == '#')
                            {
                                var points = new[]
                                {
                                    (rowIndex, colIndex),
                                    (rowIndex + dr, colIndex + dc),
                                    (rowIndex - dc, colIndex + dr),
                                    (rowIndex + dr - dc, colIndex + dc + dr)
                                }.OrderBy(p => p.Item1).ThenBy(p => p.Item2);

                                string squareId = string.Join(";", points.Select(p => $"{p.Item1},{p.Item2}"));

                                if (foundSquares.TryAdd(squareId, 0))
                                {
                                    Interlocked.Increment(ref squares);
                                    // Console.WriteLine($"Found square: Row: {rowIndex}, Col: {colIndex}");
                                }
                            }
                        } // Catch indexes over maximum index
                        catch (IndexOutOfRangeException)    { }
                        catch (ArgumentOutOfRangeException) { }
                    }
                }
            }
        });

        Console.WriteLine("\n\nPart two:\nSquares: " + squares);
    }    
}
