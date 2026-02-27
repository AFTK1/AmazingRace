using System;
using Xunit;
using AmazingRace;

namespace AmazingRace.Tests
{
    public class MazeTests
    {
        [Fact]
        public void Constructor_ThrowsOnNullGrid()
        {
            Assert.Throws<ArgumentNullException>(() => new Maze(null!, (0,0), (1,1)));
        }

        [Fact]
        public void Properties_AreSet()
        {
            var grid = new int[2,2] { {1,0},{0,1} };
            var maze = new Maze(grid, (0,0), (1,1));
            Assert.Equal(2, maze.Rows);
            Assert.Equal(2, maze.Cols);
            Assert.Equal((0,0), maze.Entrance);
            Assert.Equal((1,1), maze.Exit);
        }
    }
}
