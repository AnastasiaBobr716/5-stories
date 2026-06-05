using tetris.Models;

namespace tetris.Interfaces
{
    // Интерфейс паттерна Command: инкапсулирует выполняемую игровую операцию.
    public interface IGameCommand
    {
        void Execute();
    }
}

namespace tetris.Services
{
    public interface IGameService
    {
        Board      Board        { get; }
        GameState  State        { get; }
        Tetromino? CurrentPiece { get; }
        Tetromino? NextPiece    { get; }
        IReadOnlyList<TetrominoType> NextPieceTypes { get; }

        event EventHandler? StateChanged;
        event EventHandler? GameOver;

        void StartNewGame();
        void StartNewGame(int? seed);
        void Tick();
        void MoveLeft();
        void MoveRight();
        void MoveDown();
        void Rotate();
        void HardDrop();
        void TogglePause();
        int GetGhostRow();

        int TickCount { get; }
        int InitialSeed { get; }
        IReadOnlyList<GameAction> History { get; }
    }

    public interface IScoreService
    {
        int CalculateScore(int linesCleared, int level);
        int CalculateLevel(int totalLines);
        int CalculateDropInterval(int level);
    }
}

namespace tetris.Factories
{
    // Интерфейс паттерна Factory: централизует создание тетромино и скрывает детали конструкции фигуры.
    public interface ITetrominoFactory
    {
        Tetromino Create(TetrominoType type);
        Tetromino CreateRandom();
    }
}

namespace tetris.Strategies
{
    // Интерфейс паттерна Strategy: поведение поворота абстрактно, поэтому можно подменять разные алгоритмы поворота.
    public interface IRotationStrategy
    {
        bool[,] Rotate(bool[,] shape);
    }
}