using System;

namespace Program;

class Program {
    static void Main()
    {
        Dictionary<string, int> names = new();

        int Id(string n)
        {
            if (!names.TryGetValue(n, out int id)) names[n] = id = names.Count;
            return id;
        }

        List<(List<(int v, double c)> terms, double resX, double resY)> equations = new();

        foreach (string line in File.ReadAllLines("input.txt"))
        {
            string[] t = line.Split(' ');

            if (t[2] == "at")
            {
                string[] p = t[3].Split(',');
                equations.Add((
                    new() {(Id(t[0]), 1)},
                    double.Parse(p[0]),
                    double.Parse(p[1])
                ));
            } else if (t[2] == "between")
                equations.Add((
                    new()
                    {
                        (Id(t[0]), 2),
                        (Id(t[3]), -1),
                        (Id(t[5]), -1)
                    },
                    0, 0
                ));
            else
            {
                string[] p = t[2].Split(',');
                equations.Add((
                    new()
                    {
                        (Id(t[0]), 1),
                        (Id(t[4]), -1)
                    },
                    double.Parse(p[0]),
                    double.Parse(p[1])
                ));
            }
        }
        
        int n = names.Count, m = equations.Count;
        double[,] matrix = new double[m, n + 2];
        for (int r = 0; r < m; r++)
        {
            foreach (var (v, c) in equations[r].terms)
                matrix[r, v] += c;
            matrix[r, n] = equations[r].resX;
            matrix[r, n + 1] = equations[r].resY;
        }


        const double eps = 1e-9;
        int[] pivotRowOfCol = new int[n];
        Array.Fill(pivotRowOfCol, -1);
        int row = 0;

        for (int col = 0; col < n && row < m; col++)
        {
            int best = row;
            for (int r = row + 1; r < m; r++)
                if (Math.Abs(matrix[r, col]) > Math.Abs(matrix[best, col]))
                    best = r;

            if (Math.Abs(matrix[best, col]) < eps) continue;
            
            if (best != row)
                for (int c = 0; c < n + 2; c++)
                    (matrix[row, c], matrix[best, c]) = (matrix[best, c], matrix[row, c]);

            double div = matrix[row, col];
            for (int c = 0; c < n + 2; c++)
                matrix[row, c] /= div;

            for (int r = 0; r < m; r++)
            {
                if (r == row) continue;
                
                double f = matrix[r, col];
                if (Math.Abs(f) < eps) continue;
                
                for (int c = 0; c < n + 2; c++)
                    matrix[r, c] -= f * matrix[row, c];
            }
            
            pivotRowOfCol[col] = row;
            row++;
        }

        string Query(string goal)
        {
            int pr = pivotRowOfCol[names[goal]];

            return $"{Math.Round(matrix[pr, n])},{Math.Round(matrix[pr, n + 1])}";
        }
        
        
        
        
        Console.WriteLine("Part one:\nResult: " + Query("SHOVEL"));
        Console.WriteLine("\nPart two:\nResult: " + Query("X"));
    }
}