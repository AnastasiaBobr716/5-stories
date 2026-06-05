using System;
using System.Collections.Generic;
using System.Linq;
using tetris.Factories;
using tetris.Models;
using tetris.Strategies;

namespace tetris.Services;

public class GameService : IGameService
{
    private readonly ITetrominoFactory _factory;
    private readonly IRotationStrategy _rotationStrategy;
    private readonly IScoreService     _scoreService;

    private readonly Queue<TetrominoType> _nextQueue = new();
    private readonly List<GameAction> _history = new();
    private Random _rng;
    private int _initialSeed;

    public Board      Board        { get; } = new();
    public GameState  State        { get; } = new();
    public Tetromino? CurrentPiece { get; private set; }
    public Tetromino? NextPiece    { get; private set; }
    public IReadOnlyList<TetrominoType> NextPieceTypes => _nextQueue.ToArray();
    public int TickCount { get; private set; }
    public int InitialSeed => _initialSeed;
    public IReadOnlyList<GameAction> History => _history.AsReadOnly();

    // Паттерн Observer: публикует события изменения состояния игры и завершения игры.
    // Подписчики, такие как GameViewModel, могут реагировать, не зная о GameService.
    public event EventHandler? StateChanged;
    public event EventHandler? GameOver;

    public GameService(
        ITetrominoFactory factory,
        IRotationStrategy rotationStrategy,
        IScoreService     scoreService,
        int?              seed = null)
    {
        _factory          = factory;
        _rotationStrategy = rotationStrategy;
        _scoreService     = scoreService;
        _initialSeed      = seed ?? Environment.TickCount;
        _rng              = new Random(_initialSeed);
    }

    public void StartNewGame() => StartNewGame(null);

    public void StartNewGame(int? seed)
    {
        _initialSeed = seed ?? Environment.TickCount;
        _rng         = new Random(_initialSeed);
        TickCount    = 0;
        _history.Clear();
        _nextQueue.Clear();

        Board.Clear();
        State.Score        = 0;
        State.Level        = 1;
        State.LinesCleared = 0;
        State.IsGameOver   = false;
        State.IsPaused     = false;
        NextPiece          = GetNextPiece();
        SpawnPiece();
        Notify();
    }

    public void Tick()
    {
        if (State.IsGameOver || State.IsPaused) return;
        TickCount++;
        if (!TryMoveDown()) PlacePiece();
        Notify();
    }

    public void MoveLeft()
    {
        if (!CanAct()) return;
        CurrentPiece!.Col--;
        if (!IsValidPosition(CurrentPiece)) CurrentPiece.Col++;
        RecordAction(GameActionType.MoveLeft);
        Notify();
    }

    public void MoveRight()
    {
        if (!CanAct()) return;
        CurrentPiece!.Col++;
        if (!IsValidPosition(CurrentPiece)) CurrentPiece.Col--;
        RecordAction(GameActionType.MoveRight);
        Notify();
    }

    public void MoveDown()
    {
        if (!CanAct()) return;
        if (!TryMoveDown()) PlacePiece();
        RecordAction(GameActionType.MoveDown);
        Notify();
    }

    public void Rotate()
    {
        if (!CanAct()) return;
        var originalShape     = CurrentPiece!.Shape;
        CurrentPiece.Shape    = _rotationStrategy.Rotate(CurrentPiece.Shape);
        if (!IsValidPosition(CurrentPiece)) CurrentPiece.Shape = originalShape;
        RecordAction(GameActionType.Rotate);
        Notify();
    }

    public void HardDrop()
    {
        if (!CanAct()) return;
        while (TryMoveDown()) { }
        PlacePiece();
        RecordAction(GameActionType.Drop);
        Notify();
    }

    public void TogglePause()
    {
        if (State.IsGameOver) return;
        State.IsPaused = !State.IsPaused;
        RecordAction(GameActionType.TogglePause);
        Notify();
    }

    public int GetGhostRow()
    {
        if (CurrentPiece == null) return 0;
        int ghostRow = CurrentPiece.Row;
        while (IsValidPosition(ghostRow + 1, CurrentPiece.Col, CurrentPiece.Shape))
            ghostRow++;
        return ghostRow;
    }

    private Tetromino GetNextPiece()
    {
        if (_nextQueue.Count < 5)
            FillBag();

        var type = _nextQueue.Dequeue();
        return _factory.Create(type);
    }

    private void FillBag()
    {
        var bag = Enum.GetValues<TetrominoType>().ToList();
        Shuffle(bag, _rng);
        foreach (var piece in bag)
            _nextQueue.Enqueue(piece);
    }

    private static void Shuffle<T>(List<T> list, Random rng)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    private void RecordAction(GameActionType actionType)
    {
        _history.Add(new GameAction { Type = actionType, Tick = TickCount });
    }

    private bool CanAct() => !State.IsGameOver && !State.IsPaused && CurrentPiece != null;

    private bool TryMoveDown()
    {
        if (CurrentPiece == null) return false;
        CurrentPiece.Row++;
        if (!IsValidPosition(CurrentPiece))
        {
            CurrentPiece.Row--;
            return false;
        }
        return true;
    }

    private void PlacePiece()
    {
        if (CurrentPiece == null) return;
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
            {
                if (!CurrentPiece.Shape[r, c]) continue;
                int br = CurrentPiece.Row + r;
                int bc = CurrentPiece.Col + c;
                if (br >= 0 && br < Board.Rows && bc >= 0 && bc < Board.Cols)
                    Board.Cells[br, bc] = CurrentPiece.Color;
            }

        int cleared        = ClearFullLines();
        State.LinesCleared += cleared;
        State.Score        += _scoreService.CalculateScore(cleared, State.Level);
        State.Level         = _scoreService.CalculateLevel(State.LinesCleared);

        SpawnPiece();
    }

    private int ClearFullLines()
    {
        int count = 0;
        for (int r = Board.Rows - 1; r >= 0; r--)
        {
            if (!IsLineFull(r)) continue;

            ShiftRowsDown(r);
            count++;
            r++;
        }
        return count;
    }

    private bool IsLineFull(int row)
    {
        for (int c = 0; c < Board.Cols; c++)
            if (Board.Cells[row, c] == null) return false;
        return true;
    }

    private void ShiftRowsDown(int clearedRow)
    {
        for (int row = clearedRow; row > 0; row--)
            for (int c = 0; c < Board.Cols; c++)
                Board.Cells[row, c] = Board.Cells[row - 1, c];

        for (int c = 0; c < Board.Cols; c++)
            Board.Cells[0, c] = null;
    }

    private void SpawnPiece()
    {
        CurrentPiece     = NextPiece ?? _factory.CreateRandom();
        CurrentPiece.Row = 0;
        CurrentPiece.Col = 3;
        NextPiece        = _factory.CreateRandom();

        if (!IsValidPosition(CurrentPiece))
        {
            State.IsGameOver = true;
            GameOver?.Invoke(this, EventArgs.Empty);
        }
    }

    private bool IsValidPosition(Tetromino piece)
    {
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
            {
                if (!piece.Shape[r, c]) continue;
                int br = piece.Row + r;
                int bc = piece.Col + c;
                if (br < 0 || br >= Board.Rows || bc < 0 || bc >= Board.Cols) return false;
                if (Board.Cells[br, bc] != null) return false;
            }
        return true;
    }

    private bool IsValidPosition(int row, int col, bool[,] shape)
    {
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
            {
                if (!shape[r, c]) continue;
                int br = row + r;
                int bc = col + c;
                if (br < 0 || br >= Board.Rows || bc < 0 || bc >= Board.Cols) return false;
                if (Board.Cells[br, bc] != null) return false;
            }
        return true;
    }

    private void Notify() => StateChanged?.Invoke(this, EventArgs.Empty);
}