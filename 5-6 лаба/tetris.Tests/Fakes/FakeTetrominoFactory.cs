using tetris.Factories;
using tetris.Models;
using System.Linq;
using System.Collections.Generic;

namespace tetris.Tests.Fakes;

/// <summary>
/// Тестовая фабрика: возвращает фигуры из заранее заданной очереди.
/// Делает GameService детерминированным в тестах (аналог FakeDialogService).
/// </summary>
internal sealed class FakeTetrominoFactory : ITetrominoFactory
{
    private readonly Queue<TetrominoType> _queue;

    public FakeTetrominoFactory(params TetrominoType[] sequence)
    {
        // Дополняем очередь O-фигурами на случай, если sequence закончится
        var many = Enumerable.Repeat(TetrominoType.O, 50);
        _queue = new Queue<TetrominoType>(sequence.Concat(many));
    }

    public Tetromino Create(TetrominoType type) => new Tetromino
    {
        Type  = type,
        Shape = new bool[4, 4]
        {
            { false, true,  true,  false },
            { false, true,  true,  false },
            { false, false, false, false },
            { false, false, false, false }
        },
        Color = "#FFFFFF"
    };

    public Tetromino CreateRandom()
    {
        var type = _queue.Dequeue();
        return Create(type);
    }
}
