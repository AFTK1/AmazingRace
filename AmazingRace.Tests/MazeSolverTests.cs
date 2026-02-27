using System;
using System.Collections.Generic;
using Xunit;
using AmazingRace;

namespace AmazingRace.Tests
{
    public class MazeSolverTests
    {
        private class StubFinder : IMazePathFinder
        {
            private readonly List<(int, int)> _path;
            public StubFinder(List<(int, int)> path) => _path = path;
            public List<(int row, int col)> FindPath(Maze maze) => new List<(int row, int col)>(_path);
        }

        [Fact]
        public void Solve_DelegatesToPathFinder_ReturnsPath()
        {
            var grid = new int[2,2] { {1,0},{0,1} };
            var maze = new Maze(grid, (0,0), (1,1));
            var expected = new List<(int, int)> { (0,0), (1,1) };
            var solver = new MazeSolver(new StubFinder(expected));

            var result = solver.Solve(maze);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Solve_WhenFinderReturnsEmpty_Throws()
        {
            var grid = new int[2,2] { {1,0},{0,1} };
            var maze = new Maze(grid, (0,0), (1,1));
            var solver = new MazeSolver(new StubFinder(new List<(int,int)>()));

            Assert.Throws<InvalidOperationException>(() => solver.Solve(maze));
        }

        [Fact]
        public void Solve_WhenFinderThrows_Propagates()
        {
            var grid = new int[2,2] { {1,0},{0,1} };
            var maze = new Maze(grid, (0,0), (1,1));

            var solver = new MazeSolver(new ThrowingFinder());
            Assert.Throws<NotSupportedException>(() => solver.Solve(maze));
        }

        private class ThrowingFinder : IMazePathFinder
        {
            public List<(int row, int col)> FindPath(Maze maze) => throw new NotSupportedException("test-exception");
        }
    }
}
