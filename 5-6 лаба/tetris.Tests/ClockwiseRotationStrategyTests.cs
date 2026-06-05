using Xunit;
using tetris.Strategies;

namespace tetris.Tests;

public class ClockwiseRotationStrategyTests
{
    private readonly ClockwiseRotationStrategy _strategy = new();

    // 4 поворота возвращают исходную форму
    [Fact]
    public void Rotate_FourTimes_ReturnsOriginalShape()
    {
        var original = new bool[4, 4]
        {
            { false, true,  false, false },
            { true,  true,  true,  false },
            { false, false, false, false },
            { false, false, false, false }
        };
        var shape = original;
        for (int i = 0; i < 4; i++)
            shape = _strategy.Rotate(shape);
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
                Assert.Equal(original[r, c], shape[r, c]);
    }

    // Поворот возвращает новый массив, не тот же объект
    [Fact]
    public void Rotate_ReturnsNewArray_NotSameReference()
    {
        var shape = new bool[4, 4];
        Assert.NotSame(shape, _strategy.Rotate(shape));
    }

    // O-фигура симметрична: после поворота форма та же
    [Fact]
    public void Rotate_OShape_ShapeUnchanged()
    {
        var oShape = new bool[4, 4]
        {
            { false, true,  true,  false },
            { false, true,  true,  false },
            { false, false, false, false },
            { false, false, false, false }
        };
        var rotated = _strategy.Rotate(oShape);
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
                Assert.Equal(oShape[r, c], rotated[r, c]);
    }

    // Ключевая ячейка T-фигуры корректно перемещается при повороте
    [Fact]
    public void Rotate_TShape_CorrectCellMoved()
    {
        var tShape = new bool[4, 4]
        {
            { false, true,  false, false },
            { true,  true,  true,  false },
            { false, false, false, false },
            { false, false, false, false }
        };
        var rotated = _strategy.Rotate(tShape);
        // [1][0] → result[0][3-1] = result[0][2]
        Assert.True(rotated[0, 2]);
    }
}
