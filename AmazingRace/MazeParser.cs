using System;
using System.IO;

namespace AmazingRace
{
    public class MazeParser
    {
        private const int MINIMUM_ROW_COUNT_ALLOWED = 2;
        private const char WALL_CHARACTER = '0';
        private const char PATH_CHARACTER = '1';

        public Maze Parse(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty.");

            if (!File.Exists(filePath))
                throw new FileNotFoundException("File cannot be found.", filePath);

            var lines = File.ReadAllLines(filePath);

            if (lines.Length == 0)
                throw new InvalidDataException("File is empty");

            int rows = lines.Length;
            int cols = lines[0].Length;

            if (rows < MINIMUM_ROW_COUNT_ALLOWED)
                throw new ArgumentException("File has an insufficient number of rows");

            // Validate and build grid
            var grid = new int[rows, cols];
            (int row, int col) entrance = (-1, -1);
            (int row, int col) exit = (-1, -1);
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

            return new Maze(grid, entrance, exit);
        }
    }
}
