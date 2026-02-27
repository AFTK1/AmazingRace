using AmazingRace;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace AmazingRace.Tests
{
    public class PathFindingTests
    {
        [Fact]
        public void SmallMaze1()
        {
            var mazePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestMazes", "ValidMazes", "SmallMaze1.txt"
            );

            var parser = new MazeParser();
            var maze = parser.Parse(mazePath);
            var solver = new MazeSolver();
            var result = solver.Solve(maze);

            var expected = new List<(int, int)>
            {
                (0,1),(1,1),(2,1),(2,2),(3,2)
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void SmallMaze2()
        {
            var mazePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestMazes", "ValidMazes", "SmallMaze2.txt"
            );

            var parser = new MazeParser();
            var maze = parser.Parse(mazePath);
            var solver = new MazeSolver();
            var result = solver.Solve(maze);

            var expected = new List<(int, int)>
            {
                (0,2),(1,2),(1,1),(2,1)
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void SmallComplexMaze()
        {
            var mazePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestMazes", "ValidMazes", "SmallComplexMaze.txt"
            );

            var parser = new MazeParser();
            var maze = parser.Parse(mazePath);
            var solver = new MazeSolver();
            var result = solver.Solve(maze);

            var expected = new List<(int, int)>
            {
                (0,2),(1,2),(1,3),(2,3)
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void MediumMaze1()
        {
            var mazePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestMazes", "ValidMazes", "MediumMaze1.txt"
            );

            var parser = new MazeParser();
            var maze = parser.Parse(mazePath);
            var solver = new MazeSolver();
            var result = solver.Solve(maze);

            var expected = new List<(int, int)>
            {
                (0,1),(1,1),(1,2),(1,3),(2,3),
                (3,3),(3,2),(4,2),(5,2)
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void MediumMaze2()
        {
            var mazePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestMazes", "ValidMazes", "MediumMaze2.txt"
            );

            var parser = new MazeParser();
            var maze = parser.Parse(mazePath);
            var solver = new MazeSolver();
            var result = solver.Solve(maze);

            var expected = new List<(int, int)>
            {
                (0,1),(1,1),(2,1),(2,2),(2,3),(2,4),
                (1,4),(1,5),(1,6),(1,7),(1,8),(2,8),
                (3,8)
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void MediumComplexMaze()
        {
            var mazePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestMazes", "ValidMazes", "MediumComplexMaze.txt"
            );

            var parser = new MazeParser();
            var maze = parser.Parse(mazePath);
            var solver = new MazeSolver();
            var result = solver.Solve(maze);

            var expected = new List<(int, int)>
            {
                (0,1),(1,1),(2,1),(2,2),(2,3),(2,4),(1,4),
                (1,5),(1,6),(2,6),(3,6),(3,7),(3,8),(4,8)
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void LargeMaze1()
        {
            var mazePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestMazes", "ValidMazes", "LargeMaze1.txt"
            );

            var parser = new MazeParser();
            var maze = parser.Parse(mazePath);
            var solver = new MazeSolver();
            var result = solver.Solve(maze);

            var expected = new List<(int, int)>
            {
                (0,1),(1,1),(1,2),(1,3),(2,3),(3,3),(4,3),
                (4,4),(4,5),(5,5),(6,5),(6,6),(6,7),(6,8),
                (6,9),(5,9),(4,9),(3,9),(3,10),(3,11),(4,11),
                (5,11),(6,11),(7,11),(8,11),(8,10),(8,9),
                (8,8),(8,7),(8,6),(9,6),(9,5),(9,4),(10,4),
                (11,4)
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void LargeMaze2()
        {
            var mazePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestMazes", "ValidMazes", "LargeMaze2.txt"
            );

            var parser = new MazeParser();
            var maze = parser.Parse(mazePath);
            var solver = new MazeSolver();
            var result = solver.Solve(maze);

            var expected = new List<(int, int)>
            {
                (0,1),(1,1),(1,2),(1,3),(2,3),(3,3),(3,4),(3,5),(3,6),
                (2,6),(1,6),(1,7),(1,8),(1,9),(2,9),(3,9),(4,9),(4,10),
                (4,11),(4,12),(4,13),(4,14),(4,15),(4,16),(4,17),(3,17),
                (3,18),(3,19),(3,20),(3,21),(3,22),(3,23),(2,23),(2,24),
                (2,25),(2,26),(1,26),(1,27),(1,28),(1,29),(1,30),(2,30),
                (3,30),(3,31),(3,32),(3,33),(4,33),(4,34),(4,35),(4,36),
                (4,37),(5,37)
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void LargeComplexMaze()
        {
            var mazePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestMazes", "ValidMazes", "LargeComplexMaze.txt"
            );

            var parser = new MazeParser();
            var maze = parser.Parse(mazePath);
            var solver = new MazeSolver();
            var result = solver.Solve(maze);

            var expected = new List<(int, int)>
            {
                (0,1),(1,1),(1,2),(1,3),(1,4),(2,4),(3,4),
                (3,5),(3,6),(3,7),(3,8),(2,8),(2,9),(2,10),
                (2,11),(2,12),(2,13),(2,14),(2,15),(2,16),
                (2,17),(2,18),(3,18),(4,18),(5,18),(6,18)
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void NoPathMaze()
        {
            var mazePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestMazes", "BadMazes", "NoPathMaze.txt"
            );

            var parser = new MazeParser();
            var maze = parser.Parse(mazePath);
            var solver = new MazeSolver();
            var ex = Assert.Throws<InvalidOperationException>(() => solver.Solve(maze));
            Assert.Contains("Failed to find a valid path", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void TwoPathsMaze()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "TwoPathsMaze.txt");

            var parser = new MazeParser();
            var maze = parser.Parse(path);
            var solver = new MazeSolver();
            var ex = Assert.Throws<InvalidOperationException>(() => solver.Solve(maze));
            Assert.Contains("more than one valid path", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void BlockedStartMaze()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "TestMazes", "BadMazes", "BlockedStartMaze.txt");

            var parser = new MazeParser();
            var maze = parser.Parse(path);
            var solver = new MazeSolver();
            var ex = Assert.Throws<InvalidOperationException>(() => solver.Solve(maze));
            Assert.Contains("Failed to find a valid path", ex.Message, StringComparison.OrdinalIgnoreCase);
        }
    }
}