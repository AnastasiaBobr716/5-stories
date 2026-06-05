namespace tetris.Models;

public enum TetrominoType { I, O, T, S, Z, J, L }

public class Tetromino
{
    public TetrominoType Type  { get; set; }
    public bool[,]       Shape { get; set; } = new bool[4, 4];
    public int           Row   { get; set; }
    public int           Col   { get; set; }
    public string        Color { get; set; } = "#CCCCCC";
}

public class GameState
{
    public int  Score        { get; set; }
    public int  Level        { get; set; } = 1;
    public int  LinesCleared { get; set; }
    public bool IsGameOver   { get; set; }
    public bool IsPaused     { get; set; }
}

public class Board
{
    public const int Rows = 20;
    public const int Cols = 10;

    public string?[,] Cells { get; } = new string?[Rows, Cols];

    public void Clear()
    {
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                Cells[r, c] = null;
    }
}