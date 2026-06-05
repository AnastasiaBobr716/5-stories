using Xunit;
using tetris.Models;
using tetris.Services;
using tetris.Strategies;
using tetris.Tests.Fakes;

namespace tetris.Tests;

public class GameServiceTests
{
    private static GameService CreateService() => new GameService(
        new FakeTetrominoFactory(),
        new ClockwiseRotationStrategy(),
        new ScoreService());

    // После StartNewGame Score = 0
    [Fact]
    public void StartNewGame_ResetsScore()
    {
        var svc = CreateService();
        svc.StartNewGame();
        Assert.Equal(0, svc.State.Score);
    }

    // После StartNewGame Level = 1
    [Fact]
    public void StartNewGame_ResetsLevelTo1()
    {
        var svc = CreateService();
        svc.StartNewGame();
        Assert.Equal(1, svc.State.Level);
    }

    // После StartNewGame LinesCleared = 0
    [Fact]
    public void StartNewGame_ResetsClearedLines()
    {
        var svc = CreateService();
        svc.StartNewGame();
        Assert.Equal(0, svc.State.LinesCleared);
    }

    // После StartNewGame игра активна и не на паузе
    [Fact]
    public void StartNewGame_StateIsActiveAndNotPaused()
    {
        var svc = CreateService();
        svc.StartNewGame();
        Assert.False(svc.State.IsGameOver);
        Assert.False(svc.State.IsPaused);
    }

    // После StartNewGame CurrentPiece не null
    [Fact]
    public void StartNewGame_CurrentPieceIsNotNull()
    {
        var svc = CreateService();
        svc.StartNewGame();
        Assert.NotNull(svc.CurrentPiece);
    }

    // StartNewGame(seed) сохраняет seed
    [Fact]
    public void StartNewGame_WithSeed_SetsInitialSeed()
    {
        var svc = CreateService();
        svc.StartNewGame(42);
        Assert.Equal(42, svc.InitialSeed);
    }

    // TogglePause ставит на паузу
    [Fact]
    public void TogglePause_GameBecomesPaused()
    {
        var svc = CreateService();
        svc.StartNewGame();
        svc.TogglePause();
        Assert.True(svc.State.IsPaused);
    }

    // Два TogglePause — снимает паузу
    [Fact]
    public void TogglePause_Twice_ResumesGame()
    {
        var svc = CreateService();
        svc.StartNewGame();
        svc.TogglePause();
        svc.TogglePause();
        Assert.False(svc.State.IsPaused);
    }

    // Tick на паузе не меняет TickCount
    [Fact]
    public void Tick_WhenPaused_DoesNotAdvance()
    {
        var svc = CreateService();
        svc.StartNewGame();
        svc.TogglePause();
        int before = svc.TickCount;
        svc.Tick();
        Assert.Equal(before, svc.TickCount);
    }

    // MoveLeft уменьшает Col на 1
    [Fact]
    public void MoveLeft_DecrementsColumn()
    {
        var svc = CreateService();
        svc.StartNewGame();
        int before = svc.CurrentPiece!.Col;
        svc.MoveLeft();
        Assert.Equal(before - 1, svc.CurrentPiece.Col);
    }

    // MoveRight увеличивает Col на 1
    [Fact]
    public void MoveRight_IncrementsColumn()
    {
        var svc = CreateService();
        svc.StartNewGame();
        int before = svc.CurrentPiece!.Col;
        svc.MoveRight();
        Assert.Equal(before + 1, svc.CurrentPiece.Col);
    }

    // На паузе MoveLeft не работает
    [Fact]
    public void MoveLeft_WhenPaused_DoesNotMove()
    {
        var svc = CreateService();
        svc.StartNewGame();
        svc.TogglePause();
        int col = svc.CurrentPiece!.Col;
        svc.MoveLeft();
        Assert.Equal(col, svc.CurrentPiece.Col);
    }

    // История пуста сразу после старта
    [Fact]
    public void History_IsEmptyAfterStart()
    {
        var svc = CreateService();
        svc.StartNewGame();
        Assert.Empty(svc.History);
    }

    // MoveLeft добавляет одну запись в History
    [Fact]
    public void MoveLeft_AddsEntryToHistory()
    {
        var svc = CreateService();
        svc.StartNewGame();
        svc.MoveLeft();
        Assert.Single(svc.History);
    }

    // StartNewGame вызывает StateChanged
    [Fact]
    public void StartNewGame_RaisesStateChanged()
    {
        var svc = CreateService();
        bool raised = false;
        svc.StateChanged += (_, _) => raised = true;
        svc.StartNewGame();
        Assert.True(raised);
    }

    // GhostRow >= Row текущей фигуры
    [Fact]
    public void GetGhostRow_IsGreaterOrEqualToCurrentRow()
    {
        var svc = CreateService();
        svc.StartNewGame();
        Assert.True(svc.GetGhostRow() >= svc.CurrentPiece!.Row);
    }

    // После HardDrop спавнится новая фигура
    [Fact]
    public void HardDrop_PlacesPiece_NewCurrentPieceSpawns()
    {
        var svc = CreateService();
        svc.StartNewGame();
        var first = svc.CurrentPiece;
        svc.HardDrop();
        Assert.NotSame(first, svc.CurrentPiece);
    }
}
