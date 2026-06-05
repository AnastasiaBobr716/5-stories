namespace tetris.Services;

public class ScoreService : IScoreService
{
    private static readonly int[] LinePoints = { 0, 100, 300, 500, 800 };

    public int CalculateScore(int linesCleared, int level)
        => LinePoints[Math.Min(linesCleared, 4)] * level;

    public int CalculateLevel(int totalLines)
        => totalLines / 10 + 1;

    public int CalculateDropInterval(int level)
        => Math.Max(80, 900 - (level - 1) * 80);
}
