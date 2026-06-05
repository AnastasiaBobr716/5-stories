using Xunit;
using tetris.Factories;
using tetris.Models;

namespace tetris.Tests;

public class TetrominoFactoryTests
{
    private readonly TetrominoFactory _factory = new();

    // Create возвращает фигуру с правильным типом
    [Theory]
    [InlineData(TetrominoType.I)]
    [InlineData(TetrominoType.O)]
    [InlineData(TetrominoType.T)]
    [InlineData(TetrominoType.S)]
    [InlineData(TetrominoType.Z)]
    [InlineData(TetrominoType.J)]
    [InlineData(TetrominoType.L)]
    public void Create_AllTypes_TypePropertyMatchesArgument(TetrominoType type)
    {
        Assert.Equal(type, _factory.Create(type).Type);
    }

    // Два вызова Create возвращают независимые копии Shape
    [Fact]
    public void Create_ReturnsCopiedShape_NotSameReference()
    {
        Assert.NotSame(
            _factory.Create(TetrominoType.T).Shape,
            _factory.Create(TetrominoType.T).Shape);
    }

    // Цвет не пустой для любого типа
    [Theory]
    [InlineData(TetrominoType.I)]
    [InlineData(TetrominoType.O)]
    [InlineData(TetrominoType.T)]
    public void Create_ColorIsNotNullOrEmpty(TetrominoType type)
    {
        Assert.False(string.IsNullOrEmpty(_factory.Create(type).Color));
    }

    // I-фигура — цвет #00E5FF
    [Fact]
    public void Create_IType_HasCyanColor()
    {
        Assert.Equal("#00E5FF", _factory.Create(TetrominoType.I).Color);
    }

    // O-фигура — цвет #FFD600
    [Fact]
    public void Create_OType_HasYellowColor()
    {
        Assert.Equal("#FFD600", _factory.Create(TetrominoType.O).Color);
    }

    // Shape имеет размер 4×4
    [Fact]
    public void Create_Shape_Is4x4()
    {
        var shape = _factory.Create(TetrominoType.L).Shape;
        Assert.Equal(4, shape.GetLength(0));
        Assert.Equal(4, shape.GetLength(1));
    }

    // I-фигура: вторая строка полностью заполнена
    [Fact]
    public void Create_IType_SecondRowIsFullyFilled()
    {
        var shape = _factory.Create(TetrominoType.I).Shape;
        for (int c = 0; c < 4; c++)
            Assert.True(shape[1, c]);
    }
}
