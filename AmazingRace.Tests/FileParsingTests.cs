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
            Assert.Throws<FileNotFoundException>(() => solver.ParseFile(invalidPath));
        }

        [Fact]
        public void EmptyFilePath()
        {
            var solver = new MazeSolver();
            Assert.Throws<ArgumentException>(() => solver.ParseFile(string.Empty));
        }

        [Fact]
        public void EmptyFile()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "EmptyMaze.txt");
            var solver = new MazeSolver();
            Assert.Throws<InvalidDataException>(() => solver.ParseFile(path));
        }

        [Fact]
        public void UnevenMaze()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "UnevenMaze.txt");
            var solver = new MazeSolver();
            Assert.Throws<InvalidDataException>(() => solver.ParseFile(path));
        }

        [Fact]
        public void MazeWithMultipleEntrances()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TwoEntrancesMaze.txt");
            var solver = new MazeSolver();
            Assert.Throws<InvalidDataException>(() => solver.ParseFile(path));
        }

        [Fact]
        public void MazeWithMultipleExits()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TwoExitsMaze.txt");
            var solver = new MazeSolver();
            Assert.Throws<InvalidDataException>(() => solver.ParseFile(path));
        }

        [Fact]
        public void MazeWithOneRow()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TooSmallMaze.txt");
            var solver = new MazeSolver();
            Assert.Throws<ArgumentException>(() => solver.ParseFile(path));
        }

        [Fact]
        public void MazeWithInvalidCharacter()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "InvalidCharacterMaze.txt");
            var solver = new MazeSolver();
            Assert.Throws<InvalidDataException>(() => solver.ParseFile(path));
        }

        [Fact]
        public void MazeWithNonIntegerCharacter()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "NonIntegerMaze.txt");
            var solver = new MazeSolver();
            Assert.Throws<InvalidDataException>(() => solver.ParseFile(path));
        }
    }
}
