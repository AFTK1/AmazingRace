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

                try
                {
                    MazeSolver solver = new MazeSolver();
                    solver.ParseFile(filePath);

                    var path = solver.FindPath();

                    Console.WriteLine("Path found:");
                    foreach (var (r, c) in path)
                    {
                        Console.Write($"({r},{c}) ");
                    }
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error solving maze: {ex.Message}");
                    continue;
                }       
            }
        }
    }
}