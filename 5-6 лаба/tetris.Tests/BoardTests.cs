using Xunit;
using tetris.Models;

namespace tetris.Tests;

public class BoardTests
{
    // Размеры поля — 20 строк × 10 столбцов
    [Fact]
    public void Board_Dimensions_Are20x10()
    {
        var board = new Board();
        Assert.Equal(20, board.Cells.GetLength(0));
        Assert.Equal(10, board.Cells.GetLength(1));
    }

    // После создания все ячейки пустые (null)
    [Fact]
    public void Board_AfterCreation_AllCellsAreNull()
    {
        var board = new Board();
        for (int r = 0; r < Board.Rows; r++)
            for (int c = 0; c < Board.Cols; c++)
                Assert.Null(board.Cells[r, c]);
    }

    // Clear() сбрасывает все ячейки в null
    [Fact]
    public void Clear_AfterFill_AllCellsAreNull()
    {
        var board = new Board();
        board.Cells[5, 5] = "#FF0000";
        board.Cells[0, 0] = "#00FF00";
        board.Clear();
        for (int r = 0; r < Board.Rows; r++)
            for (int c = 0; c < Board.Cols; c++)
                Assert.Null(board.Cells[r, c]);
    }

    // Ячейке можно присвоить цвет и прочитать его обратно
    [Fact]
    public void Cells_CanStoreAndRetrieveColor()
    {
        var board = new Board();
        board.Cells[3, 7] = "#ABCDEF";
        Assert.Equal("#ABCDEF", board.Cells[3, 7]);
    }

    // Константы Rows/Cols совпадают с реальными размерами массива
    [Fact]
    public void Constants_MatchActualArrayDimensions()
    {
        var board = new Board();
        Assert.Equal(Board.Rows, board.Cells.GetLength(0));
        Assert.Equal(Board.Cols, board.Cells.GetLength(1));
    }
}
