using System;
using System.IO;
using Xunit;
using AmazingRace;

namespace AmazingRace.Tests
{
    public class FileParsingTests
    {
        [Fact]
        public void Parse_ValidMaze_ReturnsMaze()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "ValidMazes", "SmallMaze1.txt");
            var parser = new MazeParser();
            var maze = parser.Parse(path);

            Assert.Equal(4, maze.Rows);
            Assert.Equal(4, maze.Cols);
            Assert.Equal((0,1), maze.Entrance);
            Assert.Equal((3,2), maze.Exit);
            Assert.Equal(1, maze.Grid[0,1]);
        }

        [Fact]
        public void InvalidFilePath()
        {
            var invalidPath = "this/path/does/not/exist.txt";
            var parser = new MazeParser();
            Assert.Throws<FileNotFoundException>(() => parser.Parse(invalidPath));
        }

        [Fact]
        public void EmptyFilePath()
        {
            var parser = new MazeParser();
            Assert.Throws<ArgumentException>(() => parser.Parse(string.Empty));
        }

        [Fact]
        public void EmptyFile()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "EmptyMaze.txt");
            var parser = new MazeParser();
            Assert.Throws<InvalidDataException>(() => parser.Parse(path));
        }

        [Fact]
        public void UnevenMaze()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "UnevenMaze.txt");
            var parser = new MazeParser();
            Assert.Throws<InvalidDataException>(() => parser.Parse(path));
        }

        [Fact]
        public void MazeWithMultipleEntrances()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TwoEntrancesMaze.txt");
            var parser = new MazeParser();
            Assert.Throws<InvalidDataException>(() => parser.Parse(path));
        }

        [Fact]
        public void MazeWithMultipleExits()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TwoExitsMaze.txt");
            var parser = new MazeParser();
            Assert.Throws<InvalidDataException>(() => parser.Parse(path));
        }

        [Fact]
        public void MazeWithOneRow()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TooSmallMaze.txt");
            var parser = new MazeParser();
            Assert.Throws<ArgumentException>(() => parser.Parse(path));
        }

        [Fact]
        public void MazeWithInvalidCharacter()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "InvalidCharacterMaze.txt");
            var parser = new MazeParser();
            Assert.Throws<InvalidDataException>(() => parser.Parse(path));
        }

        [Fact]
        public void MazeWithNonIntegerCharacter()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "NonIntegerMaze.txt");
            var parser = new MazeParser();
            Assert.Throws<InvalidDataException>(() => parser.Parse(path));
        }
    }
}
