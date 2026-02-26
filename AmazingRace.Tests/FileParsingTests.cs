using System;
using System.IO;
using Xunit;
using AmazingRace;

namespace AmazingRace.Tests
{
    public class FileParsingTests
    {
        [Fact]
        public void InvalidFilePath()
        {
            var invalidPath = "this/path/does/not/exist.txt";
            var solver = new MazeSolver();
            var result = solver.ParseFile(invalidPath);
            Assert.False(result);
        }

        [Fact]
        public void EmptyFilePath()
        {
            var solver = new MazeSolver();
            var result = solver.ParseFile(string.Empty);
            Assert.False(result);
        }

        [Fact]
        public void EmptyFile()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "EmptyMaze.txt");
            var solver = new MazeSolver();
            var result = solver.ParseFile(path);
            Assert.False(result);
        }

        [Fact]
        public void UnevenMaze()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "UneveMaze.txt");
            var solver = new MazeSolver();
            var result = solver.ParseFile(path);
            Assert.False(result);
        }

        [Fact]
        public void MazeWithMultipleEntrances()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TwoEntrancesMaze.txt");
            var solver = new MazeSolver();
            var result = solver.ParseFile(path);
            Assert.False(result);
        }

        [Fact]
        public void MazeWithMultipleExits()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TwoExitsMaze.txt");
            var solver = new MazeSolver();
            var result = solver.ParseFile(path);
            Assert.False(result);
        }

        [Fact]
        public void MazeWithOneRow()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TooSmallMaze.txt");
            var solver = new MazeSolver();
            var result = solver.ParseFile(path);
            Assert.False(result);
        }

        [Fact]
        public void MazeWithInvalidCharacter()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "InvalidCharacterMaze.txt");
            var solver = new MazeSolver();
            var result = solver.ParseFile(path);
            Assert.False(result);
        }

        [Fact]
        public void MazeWithNonIntegerCharacter()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "NonIntegerMaze.txt");
            var solver = new MazeSolver();
            var result = solver.ParseFile(path);
            Assert.False(result);
        }
    }
}
