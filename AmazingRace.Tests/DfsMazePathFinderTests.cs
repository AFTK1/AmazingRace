using System;
using System.Collections.Generic;
using System.IO;
using Xunit;
using AmazingRace;

namespace AmazingRace.Tests
{
    public class DfsMazePathFinderTests
    {
        [Fact]
        public void FindPath_ReturnsExpected_ForSmallMaze1()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "ValidMazes", "SmallMaze1.txt");
            var parser = new MazeParser();
            var maze = parser.Parse(path);

            var finder = new DfsMazePathFinder();
            var result = finder.FindPath(maze);

            var expected = new List<(int, int)> { (0,1),(1,1),(2,1),(2,2),(3,2) };
            Assert.Equal(expected, result);
        }

        [Fact]
        public void FindPath_ThrowsOnNoPath()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "NoPathMaze.txt");
            var maze = new MazeParser().Parse(path);

            var finder = new DfsMazePathFinder();
            var ex = Assert.Throws<InvalidOperationException>(() => finder.FindPath(maze));
            Assert.Contains("Failed to find a valid path", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void FindPath_ThrowsOnMultiplePaths()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TwoPathsMaze.txt");
            var maze = new MazeParser().Parse(path);

            var finder = new DfsMazePathFinder();
            var ex = Assert.Throws<InvalidOperationException>(() => finder.FindPath(maze));
            Assert.Contains("more than one", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void FindPath_ThrowsOnNullMaze()
        {
            var finder = new DfsMazePathFinder();
            Assert.Throws<ArgumentNullException>(() => finder.FindPath(null!));
        }

        [Fact]
        public void FindPath_ReturnsExpected_ForSmallComplexMaze()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "ValidMazes", "SmallComplexMaze.txt");
            var maze = new MazeParser().Parse(path);

            var finder = new DfsMazePathFinder();
            var result = finder.FindPath(maze);

            var expected = new List<(int, int)> { (0,2),(1,2),(1,3),(2,3) };
            Assert.Equal(expected, result);
        }
    }
}