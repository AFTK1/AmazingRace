using System;
using System.Collections.Generic;

namespace AmazingRace
{
    /// <summary>
    /// Solves a provided <see cref="Maze"/> instance. The solver enumerates
    /// simple paths from entrance to exit and considers a maze valid only when
    /// exactly one such path exists.
    /// </summary>
    public class MazeSolver
    {
        private readonly IMazePathFinder _pathFinder;

        public MazeSolver()
        {
            _pathFinder = new DfsMazePathFinder();
        }

        public MazeSolver(IMazePathFinder pathFinder)
        {
            _pathFinder = pathFinder ?? throw new ArgumentNullException(nameof(pathFinder));
        }

        /// <summary>
        /// Solve the given maze by delegating to the configured path finder.
        /// </summary>
        public List<(int row, int col)> Solve(Maze maze)
        {
            var path = _pathFinder.FindPath(maze);

            if (path == null || path.Count == 0)
                throw new InvalidOperationException("Failed to find a valid path.");

            return path;
        }
    }
}
