using System;
using System.Collections.Generic;
using System.Linq;
using tetris.Models;
using tetris.Strategies;

namespace tetris.Services;

public sealed record HintMove(int Row, int Col, bool[,] Shape, string Color, double Score);

public sealed class HintService
{
    private readonly IRotationStrategy _rotationStrategy;

    public HintService(IRotationStrategy rotationStrategy)
    {
        _rotationStrategy = rotationStrategy;
    }

    public HintMove? FindBestMove(Board board, Tetromino currentPiece)
    {
        if (currentPiece == null) return null;

        var bestMove = (HintMove?)null;
        var shapes = GetAllRotations(currentPiece.Shape);

        foreach (var shape in shapes)
        {
            for (int col = -4; col < Board.Cols; col++)
            {
                if (!IsValidPosition(board, 0, col, shape)) continue;

                int row = GetDropRow(board, col, shape);
                if (row < -3) continue;

                var simulated = CloneBoard(board);
                PlacePiece(simulated, row, col, shape, currentPiece.Color);
                int linesCleared = ClearFullLines(simulated);
                var (height, holes, bumpiness) = AnalyzeBoard(simulated);
                var score = -0.5 * height - 0.8 * holes - 0.3 * bumpiness + 1.0 * linesCleared;

                if (bestMove == null || score > bestMove.Score)
                {
                    bestMove = new HintMove(row, col, shape, currentPiece.Color, score);
                }
            }
        }

        return bestMove;
    }

    private static IEnumerable<bool[,]> GetAllRotations(bool[,] original)
    {
        var shapes = new List<bool[,]>{ original };
        var current = original;

        for (int i = 1; i < 4; i++)
        {
            current = Rotate(current);
            if (!ContainsShape(shapes, current))
                shapes.Add(current);
        }

        return shapes;

        static bool[,] Rotate(bool[,] shape)
        {
            var result = new bool[4, 4];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    result[c, 3 - r] = shape[r, c];
            return result;
        }

        static bool ContainsShape(List<bool[,]> shapes, bool[,] candidate)
        {
            return shapes.Any(shape => IsSame(shape, candidate));

            static bool IsSame(bool[,] a, bool[,] b)
            {
                for (int r = 0; r < 4; r++)
                    for (int c = 0; c < 4; c++)
                        if (a[r, c] != b[r, c]) return false;
                return true;
            }
        }
    }

    private static int GetDropRow(Board board, int col, bool[,] shape)
    {
        int row = -4;
        while (IsValidPosition(board, row + 1, col, shape))
            row++;
        return row;
    }

    private static bool IsValidPosition(Board board, int row, int col, bool[,] shape)
    {
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
            {
                if (!shape[r, c]) continue;
                int br = row + r;
                int bc = col + c;
                if (br < 0 || br >= Board.Rows || bc < 0 || bc >= Board.Cols) return false;
                if (board.Cells[br, bc] != null) return false;
            }
        return true;
    }

    private static Board CloneBoard(Board source)
    {
        var clone = new Board();
        for (int r = 0; r < Board.Rows; r++)
            for (int c = 0; c < Board.Cols; c++)
                clone.Cells[r, c] = source.Cells[r, c];
        return clone;
    }

    private static void PlacePiece(Board board, int row, int col, bool[,] shape, string color)
    {
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
                if (shape[r, c])
                {
                    int br = row + r;
                    int bc = col + c;
                    if (br >= 0 && br < Board.Rows && bc >= 0 && bc < Board.Cols)
                        board.Cells[br, bc] = color;
                }
    }

    private static int ClearFullLines(Board board)
    {
        int count = 0;
        for (int r = Board.Rows - 1; r >= 0; r--)
        {
            bool full = true;
            for (int c = 0; c < Board.Cols; c++)
            {
                if (board.Cells[r, c] == null)
                {
                    full = false;
                    break;
                }
            }

            if (!full) continue;
            count++;
            for (int row = r; row > 0; row--)
                for (int c = 0; c < Board.Cols; c++)
                    board.Cells[row, c] = board.Cells[row - 1, c];

            for (int c = 0; c < Board.Cols; c++)
                board.Cells[0, c] = null;
            r++;
        }
        return count;
    }

    private static (int Height, int Holes, int Bumpiness) AnalyzeBoard(Board board)
    {
        var heights = new int[Board.Cols];
        var holes = 0;

        for (int c = 0; c < Board.Cols; c++)
        {
            int columnHeight = 0;
            bool seenBlock = false;
            for (int r = 0; r < Board.Rows; r++)
            {
                if (board.Cells[r, c] != null)
                {
                    if (!seenBlock)
                    {
                        seenBlock = true;
                        columnHeight = Board.Rows - r;
                    }
                }
                else if (seenBlock)
                {
                    holes++;
                }
            }
            heights[c] = columnHeight;
        }

        int bumpiness = 0;
        for (int c = 0; c < Board.Cols - 1; c++)
            bumpiness += Math.Abs(heights[c] - heights[c + 1]);

        return (heights.Sum(), holes, bumpiness);
    }
}
