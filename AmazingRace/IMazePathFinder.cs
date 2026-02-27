using System.Collections.Generic;

namespace AmazingRace
{
    public interface IMazePathFinder
    {
        List<(int row, int col)> FindPath(Maze maze);
    }
}
