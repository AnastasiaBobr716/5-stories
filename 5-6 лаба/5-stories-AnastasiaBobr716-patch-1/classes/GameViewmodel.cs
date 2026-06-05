using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using System.Threading.Tasks;
using tetris.Commands;
using tetris.Interfaces;
using tetris.Factories;
using tetris.Models;
using tetris.Services;
using tetris.Strategies;


namespace tetris.ViewModels;

public class GameViewModel : INotifyPropertyChanged
{
    private readonly IGameService    _gameService;
    private readonly IScoreService   _scoreService;
    private readonly ITetrominoFactory _previewFactory;
    private readonly HintService     _hintService;
    private readonly AnalysisService _analysisService;
    private readonly ReplayService   _replayService;
    private readonly TrainingService _trainingService;
    private readonly DispatcherTimer _timer;

    public Board      Board        => _gameService.Board;
    public Tetromino? CurrentPiece => _gameService.CurrentPiece;
    public Tetromino? NextPiece    => _gameService.NextPiece;
    public ObservableCollection<Tetromino> NextPieces { get; } = new();

    private int _score;
    public int Score
    {
        get => _score;
        private set { _score = value; OnPropertyChanged(); }
    }

    private int _level;
    public int Level
    {
        get => _level;
        private set { _level = value; OnPropertyChanged(); }
    }

    private int _lines;
    public int LinesCleared
    {
        get => _lines;
        private set { _lines = value; OnPropertyChanged(); }
    }

    private bool _isPaused;
    public bool IsPaused
    {
        get => _isPaused;
        private set { _isPaused = value; OnPropertyChanged(); }
    }

    private bool _isGameOver;
    public bool IsGameOver
    {
        get => _isGameOver;
        private set { _isGameOver = value; OnPropertyChanged(); }
    }

    private HintMove? _bestHint;
    public HintMove? BestHint
    {
        get => _bestHint;
        private set { _bestHint = value; OnPropertyChanged(); }
    }

    private BoardAnalysis _analysis = new BoardAnalysis(0, 0, 0, new int[Board.Cols], "LOW", 0);
    public BoardAnalysis Analysis
    {
        get => _analysis;
        private set { _analysis = value; OnPropertyChanged(); }
    }

    public GameMode Mode { get; private set; } = GameMode.Normal;
    public TrainingTask? CurrentTask { get; private set; }
    public ReplayService ReplayService => _replayService;

public MoveLeftCommand  MoveLeftCommand  { get; }
public MoveRightCommand MoveRightCommand { get; }
public MoveDownCommand  MoveDownCommand  { get; }
public HardDropCommand  HardDropCommand  { get; }
public RotateCommand    RotateCommand    { get; }

    public event EventHandler?        StateChanged;
    public event EventHandler?        GameOver;
    public event PropertyChangedEventHandler? PropertyChanged;

    public GameViewModel()
    {
        _scoreService    = new ScoreService();
        _gameService     = new GameService(
            new TetrominoFactory(),
            new ClockwiseRotationStrategy(),
            _scoreService);
        _previewFactory  = new TetrominoFactory();
        _hintService     = new HintService(new ClockwiseRotationStrategy());
        _analysisService = new AnalysisService();
        _replayService   = new ReplayService(_gameService);
        _trainingService = new TrainingService();

        MoveLeftCommand  = new MoveLeftCommand(_gameService);
        MoveRightCommand = new MoveRightCommand(_gameService);
        MoveDownCommand  = new MoveDownCommand(_gameService);
        HardDropCommand  = new HardDropCommand(_gameService);
        RotateCommand    = new RotateCommand(_gameService);

        // Паттерн Observer: ViewModel подписывается на события GameService и переопубликует их для View.
        _gameService.StateChanged += OnStateChanged;
        _gameService.GameOver     += OnGameOver;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _timer.Tick += (_, _) => _gameService.Tick();
    }

    public void StartNewGame()
    {
        Mode = GameMode.Normal;
        CurrentTask = null;
        IsGameOver = false;
        IsPaused   = false;
        OnPropertyChanged(nameof(Mode));
        OnPropertyChanged(nameof(CurrentTask));

        _gameService.StartNewGame();
        RefreshState();
        _timer.Interval = TimeSpan.FromMilliseconds(500);
        _timer.Start();
    }

    public void TogglePause()
    {
        _gameService.TogglePause();
        IsPaused = _gameService.State.IsPaused;
    }

    public void StartReplay(double speed)
    {
        _replayService.StartReplay(speed);
    }

    public async Task LoadTrainingTasksAsync(string path)
    {
        await _trainingService.LoadTasksAsync(path);
    }

    public void StartTrainingTask(int index)
    {
        var task = _trainingService.GetNextTask();
        if (task == null) return;
        CurrentTask = task;
        Mode = GameMode.Training;
        OnPropertyChanged(nameof(CurrentTask));
        OnPropertyChanged(nameof(Mode));
    }

    public int GetGhostRow() => _gameService.GetGhostRow();

    private void RefreshState()
    {
        Score        = _gameService.State.Score;
        Level        = _gameService.State.Level;
        LinesCleared = _gameService.State.LinesCleared;
        IsPaused     = _gameService.State.IsPaused;
        IsGameOver   = _gameService.State.IsGameOver;

        RefreshNextPieces();
        UpdateHint();
        AnalyseBoard();

        OnPropertyChanged(nameof(Board));
        OnPropertyChanged(nameof(CurrentPiece));
        OnPropertyChanged(nameof(NextPiece));

        int interval = _scoreService.CalculateDropInterval(Level);
        if ((int)_timer.Interval.TotalMilliseconds != interval)
            _timer.Interval = TimeSpan.FromMilliseconds(interval);
    }

    private void RefreshNextPieces()
    {
        NextPieces.Clear();
        foreach (var type in _gameService.NextPieceTypes.Take(5))
            NextPieces.Add(_previewFactory.Create(type));
        OnPropertyChanged(nameof(NextPieces));
    }

    private void UpdateHint()
    {
        BestHint = _gameService.CurrentPiece is null
            ? null
            : _hintService.FindBestMove(_gameService.Board, _gameService.CurrentPiece);
    }

    private void AnalyseBoard()
    {
        Analysis = _analysisService.Analyze(_gameService.Board);
    }

    private void OnStateChanged(object? sender, EventArgs e)
    {
        RefreshState();
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnGameOver(object? sender, EventArgs e)
    {
        IsGameOver = true;
        OnPropertyChanged(nameof(IsGameOver));
        _timer.Stop();
        GameOver?.Invoke(this, EventArgs.Empty);
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}