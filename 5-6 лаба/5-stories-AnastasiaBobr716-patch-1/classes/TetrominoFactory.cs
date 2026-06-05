using tetris.Models;

namespace tetris.Factories;

// Паттерн Factory: создаёт объекты Tetromino из определений типов и скрывает детали конструкции.
// Клиенты зависят от ITetrominoFactory, что делает логику создания заменяемой и переиспользуемой.
public class TetrominoFactory : ITetrominoFactory
{
    private static readonly Random _rng = new();

    private static readonly Dictionary<TetrominoType, (bool[,] Shape, string Color)> _definitions = new()
    {
        [TetrominoType.I] = (new bool[4, 4]
        {
            { false, false, false, false },
            { true,  true,  true,  true  },
            { false, false, false, false },
            { false, false, false, false }
        }, "#00E5FF"),

        [TetrominoType.O] = (new bool[4, 4]
        {
            { false, true,  true,  false },
            { false, true,  true,  false },
            { false, false, false, false },
            { false, false, false, false }
        }, "#FFD600"),

        [TetrominoType.T] = (new bool[4, 4]
        {
            { false, true,  false, false },
            { true,  true,  true,  false },
            { false, false, false, false },
            { false, false, false, false }
        }, "#D500F9"),

        [TetrominoType.S] = (new bool[4, 4]
        {
            { false, true,  true,  false },
            { true,  true,  false, false },
            { false, false, false, false },
            { false, false, false, false }
        }, "#00E676"),

        [TetrominoType.Z] = (new bool[4, 4]
        {
            { true,  true,  false, false },
            { false, true,  true,  false },
            { false, false, false, false },
            { false, false, false, false }
        }, "#FF1744"),

        [TetrominoType.J] = (new bool[4, 4]
        {
            { true,  false, false, false },
            { true,  true,  true,  false },
            { false, false, false, false },
            { false, false, false, false }
        }, "#2979FF"),

        [TetrominoType.L] = (new bool[4, 4]
        {
            { false, false, true,  false },
            { true,  true,  true,  false },
            { false, false, false, false },
            { false, false, false, false }
        }, "#FF6D00"),
    };

    public Tetromino Create(TetrominoType type)
    {
        var (shape, color) = _definitions[type];
        return new Tetromino
        {
            Type  = type,
            Shape = (bool[,])shape.Clone(),
            Color = color
        };
    }

    public Tetromino CreateRandom()
    {
        var types = Enum.GetValues<TetrominoType>();
        return Create(types[_rng.Next(types.Length)]);
    }
}
