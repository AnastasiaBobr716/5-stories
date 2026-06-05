using Xunit;
using tetris.Services;
using tetris.Models;

namespace tetris.Tests;

public class AnalysisServiceTests
{
    private readonly AnalysisService _svc = new();

    // На пустом поле все метрики = 0
    [Fact]
    public void Analyze_EmptyBoard_AllMetricsAreZero()
    {
        var result = _svc.Analyze(new Board());
        Assert.Equal(0, result.AggregateHeight);
        Assert.Equal(0, result.Holes);
        Assert.Equal(0, result.Bumpiness);
    }

    // На пустом поле риск LOW
    [Fact]
    public void Analyze_EmptyBoard_RiskIsLow()
    {
        Assert.Equal("LOW", _svc.Analyze(new Board()).RiskLevel);
    }

    // На пустом поле ScorePotential = 100
    [Fact]
    public void Analyze_EmptyBoard_ScorePotentialIs100()
    {
        Assert.Equal(100, _svc.Analyze(new Board()).ScorePotential);
    }

    // Одна ячейка в нижней строке столбца 0 → высота = 1
    [Fact]
    public void Analyze_OneBlock_ColumnHeightIs1()
    {
        var board = new Board();
        board.Cells[Board.Rows - 1, 0] = "#FF0000";
        Assert.Equal(1, _svc.Analyze(board).ColumnHeights[0]);
    }

    // Ячейка вверху при пустых ниже → дырки > 0
    [Fact]
    public void Analyze_Hole_CountedCorrectly()
    {
        var board = new Board();
        board.Cells[0, 0] = "#FF0000";
        Assert.True(_svc.Analyze(board).Holes > 0);
    }

    // ColumnHeights имеет Board.Cols элементов
    [Fact]
    public void Analyze_ColumnHeights_HasCorrectLength()
    {
        Assert.Equal(Board.Cols, _svc.Analyze(new Board()).ColumnHeights.Length);
    }

    // Разная высота соседних столбцов → Bumpiness > 0
    [Fact]
    public void Analyze_UnevenBoard_BumpinessIsPositive()
    {
        var board = new Board();
        board.Cells[Board.Rows - 1, 0] = "#FF";
        Assert.True(_svc.Analyze(board).Bumpiness > 0);
    }
}
