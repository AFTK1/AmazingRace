using System;
using System.Collections.Generic;

namespace AmazingRace
{
    public class Maze
    {
        public int Rows { get; }
        public int Cols { get; }
        public int[,] Grid { get; }
        public (int row, int col) Entrance { get; }
        public (int row, int col) Exit { get; }

        public Maze(int[,] grid, (int row, int col) entrance, (int row, int col) exit)
        {
            Grid = grid ?? throw new ArgumentNullException(nameof(grid));
            Rows = grid.GetLength(0);
            Cols = grid.GetLength(1);
            Entrance = entrance;
            Exit = exit;
        }
    }
}
