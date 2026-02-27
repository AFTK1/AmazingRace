using System;
using System.IO;

namespace AmazingRace
{
    public class MazeParser
    {
        /// <summary>
        /// Parses a text file representation of a maze into a <see cref="Maze"/>
        /// instance. The parser validates the file for shape, allowed characters
        /// and that exactly one entrance and one exit exist.
        /// </summary>
        private const int MINIMUM_ROW_COUNT_ALLOWED = 2;
        private const char WALL_CHARACTER = '0';
        private const char PATH_CHARACTER = '1';

        /// <summary>
        /// Read and validate the maze file at <paramref name="filePath"/>,
        /// returning a constructed <see cref="Maze"/> on success.
        /// </summary>
        /// <param name="filePath">Path to the maze text file.</param>
        /// <returns>A <see cref="Maze"/> instance representing the parsed maze.</returns>
        /// <exception cref="ArgumentException">When the filePath is empty or the file has too few rows.</exception>
        /// <exception cref="FileNotFoundException">When the file does not exist.</exception>
        /// <exception cref="InvalidDataException">When the file contents are invalid.</exception>
        public Maze Parse(string filePath)
        {
            ValidateFilePath(filePath);

            var lines = File.ReadAllLines(filePath);

            if (lines.Length == 0)
                throw new InvalidDataException("File is empty");

            if (lines.Length < MINIMUM_ROW_COUNT_ALLOWED)
                throw new ArgumentException("File has an insufficient number of rows");

            BuildMaze(lines, out var grid, out var entrance, out var exit);

            return new Maze(grid, entrance, exit);
        }

        /// <summary>
        /// Validate that the provided file path is not empty and the file exists.
        /// Throws specific exceptions when validation fails.
        /// </summary>
        /// <param name="filePath">The file path to validate.</param>
        private static void ValidateFilePath(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty.");

            if (!File.Exists(filePath))
                throw new FileNotFoundException("File cannot be found.", filePath);
        }

        /// <summary>
        /// Convert the provided lines into a grid and locate the entrance and exit.
        /// This method validates row lengths, allowed characters and that exactly
        /// one entrance and one exit are present.
        /// </summary>
        /// <param name="lines">Array of maze text lines.</param>
        /// <param name="grid">Output grid of integers (0/1).</param>
        /// <param name="entrance">Output entrance coordinates.</param>
        /// <param name="exit">Output exit coordinates.</param>
        private static void BuildMaze(string[] lines, out int[,] grid, out (int row, int col) entrance, out (int row, int col) exit)
        {
            int rows = lines.Length;
            int cols = lines[0].Length;

            grid = new int[rows, cols];
            entrance = (-1, -1);
            exit = (-1, -1);

            int entranceCount = 0;
            int exitCount = 0;

            for (int i = 0; i < rows; i++)
            {
                if (lines[i].Length != cols)
                    throw new InvalidDataException("File has uneven rows");

                for (int j = 0; j < cols; j++)
                {
                    char ch = lines[i][j];

                    if (ch != WALL_CHARACTER && ch != PATH_CHARACTER)
                        throw new InvalidDataException("File contains invalid characters");

                    int val = ch - '0';
                    grid[i, j] = val;

                    if (val == 1)
                    {
                        if (i == 0)
                        {
                            entranceCount++;
                            entrance = (i, j);
                        }

                        if (i == rows - 1)
                        {
                            exitCount++;
                            exit = (i, j);
                        }
                    }
                }
            }

            if (entranceCount != 1 || exitCount != 1)
                throw new InvalidDataException("File must contain exactly one entrance and one exit");
        }
    }
}