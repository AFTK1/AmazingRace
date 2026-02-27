using System;
using System.Collections.Generic;
using System.IO;

namespace AmazingRace
{
    /// <summary>
    /// DFS-based implementation of <see cref="IMazePathFinder"/>.
    /// </summary>
    public class DfsMazePathFinder : IMazePathFinder
    {
        // instance fields used by the recursive DFS implementation
        private Maze? _maze;
        private int[,]? _grid;
        private bool[,]? _visited;
        private int _rows;
        private int _cols;
        private List<(int, int)>? _current;
        private List<(int, int)>? _foundPath;
        private int _pathCount;

        /// <summary>
        /// Find a unique simple path from the maze entrance to exit. Throws when
        /// there are zero or multiple paths.
        /// </summary>
        public List<(int row, int col)> FindPath(Maze maze)
        {
            if (maze == null) throw new ArgumentNullException(nameof(maze));

            // initialize instance state for this run
            _maze = maze;
            _rows = maze.Rows;
            _cols = maze.Cols;
            _grid = maze.Grid;

            // validate entrance and exit
            if (maze.Entrance.row < 0 || maze.Entrance.col < 0 ||
                maze.Exit.row < 0 || maze.Exit.col < 0)
            {
                throw new InvalidDataException("Maze has invalid entrance or exit");
            }

            _visited = new bool[_rows, _cols];
            _current = new List<(int, int)>();
            _foundPath = null;
            _pathCount = 0;

            // start recursive search
            DFS(maze.Entrance.row, maze.Entrance.col);

            if (_pathCount > 1) throw new InvalidOperationException("Found more than one valid path");
            if (_pathCount == 0) throw new InvalidOperationException("Failed to find a valid path");

            return new List<(int, int)>(_foundPath!);
        }

        /// <summary>
        /// Recursive DFS using instance fields. Signature keeps only row/col
        /// so the recursive calls are concise.
        /// </summary>
        private void DFS(int r, int c)
        {
            if (_pathCount > 1) return;
            if (r < 0 || c < 0 || r >= _rows || c >= _cols) return;
            if (_grid![r, c] == 0 || _visited![r, c]) return;

            _visited[r, c] = true;
            _current!.Add((r, c));

            if (r == _maze!.Exit.row && c == _maze.Exit.col)
            {
                _pathCount++;
                if (_pathCount == 1) _foundPath = new List<(int, int)>(_current);
            }
            else
            {
                DFS(r - 1, c);
                DFS(r + 1, c);
                DFS(r, c - 1);
                DFS(r, c + 1);
            }

            _current.RemoveAt(_current.Count - 1);
            _visited[r, c] = false;
        }
    }
}
