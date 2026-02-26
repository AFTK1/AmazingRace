namespace AmazingRace
{
    /// <summary>
    /// Parses and solves text-based mazes.
    /// </summary>
    public class MazeSolver
    {
        private int[,] _maze = null!;
        private bool[,] _visited = null!;
        private List<(int row, int col)> _currentPath;
        private List<(int row, int col)> _solutionPath;
        private (int row, int col) _entrance;
        private (int row, int col) _exit;
        private int _pathCount;

        public int PathCount 
        {
            get => _pathCount;            
        }

        public MazeSolver() {
            _currentPath = new List<(int, int)>();
            _solutionPath = new List<(int, int)>();
        }

        /// <summary>
        /// Parse the maze file
        /// </summary>
        /// <param name="filePath">Path to the maze file</param>
        /// <returns>
        /// True when the file was parsed successfully, otherwise false
        /// </returns>
        public bool ParseFile(string filePath)
        {
            // exit early if filePath is null or file does not exist
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return false;

            var lines = File.ReadAllLines(filePath);

            if (lines.Length == 0) // check if file is empty
                return false;

            int rows = lines.Length;
            int cols = lines[0].Length;

            if (rows < 2) // check if there are at least 2 rows for entrance and exit
                return false;

            _maze = new int[rows, cols];
            _visited = new bool[rows, cols];
            _entrance = (-1, -1);
            _exit = (-1, -1);

            return LoadMaze(lines, rows, cols);
        }

        /// <summary>
        /// Take string array of maze lines and load it into 2d int array
        /// </summary>
        /// <param name="lines">String array of each line in the maze</param>
        /// <param name="rows">Number of rows in maze</param>
        /// <param name="cols">Number of cols in maze</param>
        /// <returns>
        /// True when the file was parsed successfully, otherwise false
        /// </returns>
        private bool LoadMaze(string[] lines, int rows, int cols)
        {
            int entranceCount = 0;
            int exitCount = 0;

            for (int i = 0; i < rows; i++)
            {
                if (lines[i].Length != cols) // check if all rows have the same number of columns
                    return false;

                for (int j = 0; j < cols; j++)
                {
                    char currentChar = lines[i][j];
                    if (currentChar != '0' && currentChar != '1') // check if cell value is either 0 or 1
                        return false;

                    int value = Convert.ToInt32(currentChar.ToString());

                    // save entrance or exit
                    if (value == 1)
                    {
                        if (i == 0)
                        {
                            entranceCount++;
                            _entrance = (i, j);
                        }
                        if (i == rows - 1)
                        {
                            exitCount++;
                            _exit = (i, j);
                        }
                    }

                    _maze[i, j] = value;
                }
            }
            return entranceCount == 1 && exitCount == 1;
        }

        /// <summary>
        /// Find the path from entrance to exit.
        /// </summary>
        /// <returns>
        /// A list of coordinates representing valid path from entrance to exit.
        /// If there is no single valid path, returns empy list.
        /// </returns>
        public List<(int row, int col)> FindPath()
        {
            _pathCount = 0;
            _currentPath.Clear();
            _solutionPath.Clear();
            _visited = new bool[_maze.GetLength(0), _maze.GetLength(1)];

            // Start DFS from the entrance
            DFS(_entrance.row, _entrance.col);

            // if path count is 1, return the solution path, otherwise return empty list
            return _pathCount == 1 ? new List<(int, int)>(_solutionPath) : new List<(int, int)>();
        }

        /// <summary>
        /// Depth first search to find all paths from entrance to exit.
        /// </summary>
        /// <param name="r">Current row index.</param>
        /// <param name="c">Current column index.</param>
        private void DFS(int r, int c)
        {
            if (_pathCount > 1)
                return; // exit early if there is more than one path

            if (r < 0 || c < 0 || r >= _maze.GetLength(0) || c >= _maze.GetLength(1)) // check if current cell is in bounds
                return;

            if (_maze[r, c] == 0 || _visited[r, c]) // check if current cell is wall or already visited
                return;

            // if not a wall, mark as visited and add to current path
            _visited[r, c] = true;
            _currentPath.Add((r, c));

            // if current cell is the exit, increment path count and save path
            if ((r, c) == _exit)
            {
                _pathCount++;

                if (_pathCount == 1)
                    _solutionPath = new List<(int, int)>(_currentPath);
            }
            else
            {
                // continue search
                DFS(r - 1, c);
                DFS(r + 1, c);
                DFS(r, c - 1);
                DFS(r, c + 1);
            }
            
            _currentPath.RemoveAt(_currentPath.Count - 1);
            _visited[r, c] = false; 
        }
    }
}