using System;
using System.IO;
using System.Collections.Generic;

namespace AmazingRace
{
    public class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine();
                Console.Write("Enter maze file path (or 'q' to quit): ");
                string filePath = Console.ReadLine()!;

                if (string.Equals(filePath, "q", StringComparison.OrdinalIgnoreCase)) break;

                var solver = new MazeSolver();
                if (!solver.ParseFile(filePath))
                {
                    Console.WriteLine("Failed to parse maze file.");
                    continue;
                }

                var path = solver.FindPath();

                if (solver.PathCount > 1)
                {
                    Console.WriteLine("Found more than one valid path");
                    continue;
                }
                else if (solver.PathCount == 0)
                {
                    Console.WriteLine("Failed to find a valid path");
                    continue;
                }

                Console.WriteLine("Path found:");
                foreach (var (r, c) in path)
                {
                    Console.Write($"({r},{c}) ");
                }
                Console.WriteLine();
            }
        }
    }
}