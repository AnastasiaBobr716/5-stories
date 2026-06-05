using System;
using System.Collections.Generic;
using System.Windows.Threading;
using tetris.Models;

namespace tetris.Services;

public enum GameActionType
{
    MoveLeft,
    MoveRight,
    MoveDown,
    Rotate,
    Drop,
    TogglePause
}

public sealed class GameAction
{
    public GameActionType Type { get; set; }
    public int Tick { get; set; }
}

public sealed class ReplayService
{
    private readonly IGameService _gameService;
    private readonly DispatcherTimer _timer;
    private IReadOnlyList<GameAction> _history = Array.Empty<GameAction>();
    private int _nextActionIndex;
    private int _currentTick;

    public bool IsReplaying { get; private set; }
    public event EventHandler? ReplayFinished;

    public ReplayService(IGameService gameService)
    {
        _gameService = gameService;
        _timer = new DispatcherTimer();
        _timer.Tick += OnReplayTick;
    }

    public void StartReplay(double speed)
    {
        if (_gameService.History.Count == 0) return;

        _history = _gameService.History;
        _nextActionIndex = 0;
        _currentTick = 0;
        _gameService.StartNewGame(_gameService.InitialSeed);

        _timer.Interval = TimeSpan.FromMilliseconds(500 * speed);
        IsReplaying = true;
        _timer.Start();
    }

    public void StopReplay()
    {
        _timer.Stop();
        IsReplaying = false;
        ReplayFinished?.Invoke(this, EventArgs.Empty);
    }

    private void OnReplayTick(object? sender, EventArgs e)
    {
        _currentTick++;

        while (_nextActionIndex < _history.Count && _history[_nextActionIndex].Tick == _currentTick)
        {
            ExecuteAction(_history[_nextActionIndex].Type);
            _nextActionIndex++;
        }

        if (_nextActionIndex >= _history.Count)
            StopReplay();
    }

    private void ExecuteAction(GameActionType actionType)
    {
        switch (actionType)
        {
            case GameActionType.MoveLeft:   _gameService.MoveLeft(); break;
            case GameActionType.MoveRight:  _gameService.MoveRight(); break;
            case GameActionType.MoveDown:   _gameService.MoveDown(); break;
            case GameActionType.Rotate:     _gameService.Rotate(); break;
            case GameActionType.Drop:       _gameService.HardDrop(); break;
            case GameActionType.TogglePause: _gameService.TogglePause(); break;
        }
    }
}
