# Amazing Race – Maze Solver

A .NET console application that parses a text-based maze and outputs the single valid path from entrance to exit.

---

## Problem Summary

**Input**
- `.txt` files containing `0`s and `1`s

**Definitions**
- `1` = valid path  
- `0` = wall  

**Constraints**
- One entrance (a single `1` in the first row)
- One exit (a single `1` in the last row)
- Can only move up, down, left, or right
- There is only one complete path

---

**Example Output**:
`(0,1) (1,1) (2,1) (2,2) (3,2)`

---

## Solution Approach

- The maze is parsed into a 2D grid
- Entrance and exit are detected during parsing
- The path is found using Depth-First Search

If no valid path exists, or if multiple paths are found, no solution is returned.

---

## Testing

Tests are written using xUnit and cover:
- Invalid maze files
- Input validation
- Mazes with no valid path
- Mazes with multiple paths
- Correct path discovery
