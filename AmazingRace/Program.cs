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
                    var parser = new MazeParser();
                    var maze = parser.Parse(filePath);

                    var solver = new MazeSolver();
                    var path = solver.Solve(maze);

                    Console.WriteLine("Path found:");
                    foreach (var (r, c) in path)
                    {
                        Console.Write($"({r},{c}) ");
                    }
                    Console.WriteLine();
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("File not found.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Invalid input: {ex.Message}");
                }
                catch (InvalidDataException ex)
                {
                    Console.WriteLine($"Invalid maze: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception)
                {
                    Console.WriteLine("Unexpected error occurred.");
                }
            }
        }
    }
}