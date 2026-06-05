using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using tetris.Models;
using tetris.ViewModels;

namespace tetris;

public partial class MainWindow : Window
{
    private const int CellSize    = 30;
    private const int Rows        = Board.Rows;
    private const int Cols        = Board.Cols;
    private const int PreviewCell = 20;

    private readonly GameViewModel _viewModel;

    private readonly Rectangle[,] _boardCells   = new Rectangle[Rows, Cols];
    private readonly Rectangle[,] _previewCells = new Rectangle[4, 4];

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new GameViewModel();
        DataContext = _viewModel;

        // Паттерн Observer: View подписывается на события ViewModel,
        // чтобы перерисовывать экран при каждом изменении состояния игры.
        _viewModel.StateChanged += (_, _) => Render();
        _viewModel.GameOver     += (_, _) => OnGameOver();

        BuildBoardCells();
        BuildPreviewCells();

        Focusable = true;
        Focus();
    }


    private void BuildBoardCells()
    {
        var emptyBrush = (Brush)FindResource("EmptyCell");
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
            {
                var rect = new Rectangle
                {
                    Width   = CellSize - 2,
                    Height  = CellSize - 2,
                    RadiusX = 4,
                    RadiusY = 4,
                    Fill    = emptyBrush
                };
                System.Windows.Controls.Canvas.SetLeft(rect, c * CellSize + 1);
                System.Windows.Controls.Canvas.SetTop (rect, r * CellSize + 1);
                BoardCanvas.Children.Add(rect);
                _boardCells[r, c] = rect;
            }
    }

    private void BuildPreviewCells()
    {
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
            {
                var rect = new Rectangle
                {
                    Width   = PreviewCell - 2,
                    Height  = PreviewCell - 2,
                    RadiusX = 4,
                    RadiusY = 4,
                    Fill    = Brushes.Transparent
                };
                System.Windows.Controls.Canvas.SetLeft(rect, c * PreviewCell + 1);
                System.Windows.Controls.Canvas.SetTop (rect, r * PreviewCell + 1);
                PreviewCanvas.Children.Add(rect);
                _previewCells[r, c] = rect;
            }
    }

    private void Render()
    {
        var emptyBrush = (Brush)FindResource("EmptyCell");

        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                _boardCells[r, c].Fill = emptyBrush;

        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
            {
                var hex = _viewModel.Board.Cells[r, c];
                if (hex != null)
                    _boardCells[r, c].Fill = HexBrush(hex);
            }

        var current = _viewModel.CurrentPiece;
        if (current != null)
        {
            int ghostRow = _viewModel.GetGhostRow();

            var ghostBrush = HexBrushAlpha(current.Color, 55);
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                {
                    if (!current.Shape[r, c]) continue;
                    int br = ghostRow + r, bc = current.Col + c;
                    if (InBounds(br, bc) && _boardCells[br, bc].Fill == emptyBrush)
                        _boardCells[br, bc].Fill = ghostBrush;
                }
        }

        if (current != null)
        {
            var brush = HexBrush(current.Color);
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                {
                    if (!current.Shape[r, c]) continue;
                    int br = current.Row + r, bc = current.Col + c;
                    if (InBounds(br, bc))
                        _boardCells[br, bc].Fill = brush;
                }
        }

        var hint = _viewModel.BestHint;
        if (hint != null)
        {
            var hintBrush = HexBrushAlpha("#FFFF00", 90);
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                {
                    if (!hint.Shape[r, c]) continue;
                    int br = hint.Row + r, bc = hint.Col + c;
                    if (InBounds(br, bc) && _boardCells[br, bc].Fill == emptyBrush)
                        _boardCells[br, bc].Fill = hintBrush;
                }
        }

        RenderPreview();
    }

    private void RenderPreview()
    {
        var emptyBrush = (Brush)FindResource("EmptyCell");
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
                _previewCells[r, c].Fill = emptyBrush;

        var next = _viewModel.NextPiece;
        if (next == null) return;

        var brush = HexBrush(next.Color);
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
            {
                if (!next.Shape[r, c]) continue;
                _previewCells[r, c].Fill = brush;
            }
    }

    private static bool InBounds(int r, int c) =>
        r >= 0 && r < Rows && c >= 0 && c < Cols;


    private static SolidColorBrush HexBrush(string hex)
    {
        var color = (Color)ColorConverter.ConvertFromString(hex);
        return new SolidColorBrush(color);
    }

    private static SolidColorBrush HexBrushAlpha(string hex, byte alpha)
    {
        var color = (Color)ColorConverter.ConvertFromString(hex);
        return new SolidColorBrush(Color.FromArgb(alpha, color.R, color.G, color.B));
    }


    private void OnGameOver()
    {
        OverlayTitle.Text    = "GAME OVER";
        OverlaySubtitle.Text = $"Score: {_viewModel.Score}";
        PlayButton.Content   = "NEW GAME";
        StartOverlay.Visibility = Visibility.Visible;
    }


    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        StartOverlay.Visibility = Visibility.Collapsed;
        PauseOverlay.Visibility = Visibility.Collapsed;
        _viewModel.StartNewGame();
        Focus();
    }

    private void PauseButton_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.TogglePause();
        PauseOverlay.Visibility = _viewModel.IsPaused
            ? Visibility.Visible : Visibility.Collapsed;
        Focus();
    }


    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        switch (e.Key)
        {
            case Key.Left:   _viewModel.MoveLeftCommand.Execute();  break;
            case Key.Right:  _viewModel.MoveRightCommand.Execute(); break;
            case Key.Down:   _viewModel.MoveDownCommand.Execute();  break;
            case Key.Up:     _viewModel.RotateCommand.Execute();    break;
            case Key.Space:  _viewModel.HardDropCommand.Execute();  break;
            case Key.Escape:
                _viewModel.TogglePause();
                PauseOverlay.Visibility = _viewModel.IsPaused
                    ? Visibility.Visible : Visibility.Collapsed;
                break;
        }
    }
}
