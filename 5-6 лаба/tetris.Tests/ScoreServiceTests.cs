using Xunit;
using tetris.Services;

namespace tetris.Tests;

public class ScoreServiceTests
{
    private readonly ScoreService _svc = new();

    // 0 линий → 0 очков
    [Fact]
    public void CalculateScore_ZeroLines_ReturnsZero()
    {
        Assert.Equal(0, _svc.CalculateScore(0, 1));
        Assert.Equal(0, _svc.CalculateScore(0, 10));
    }

    // 1 линия на уровне 1 → 100
    [Fact]
    public void CalculateScore_OneLine_Level1_Returns100()
    {
        Assert.Equal(100, _svc.CalculateScore(1, 1));
    }

    // 4 линии на уровне 1 → 800 (Tetris-бонус)
    [Fact]
    public void CalculateScore_FourLines_Level1_Returns800()
    {
        Assert.Equal(800, _svc.CalculateScore(4, 1));
    }

    // Счёт масштабируется с уровнем
    [Fact]
    public void CalculateScore_OneLine_ScalesWithLevel()
    {
        Assert.Equal(300, _svc.CalculateScore(1, 3));
    }

    // Больше 4 линий обрезается до 4
    [Fact]
    public void CalculateScore_MoreThanFourLines_ClampsToFour()
    {
        Assert.Equal(_svc.CalculateScore(4, 1), _svc.CalculateScore(5, 1));
    }

    // 0 линий → уровень 1
    [Fact]
    public void CalculateLevel_ZeroLines_ReturnsLevel1()
    {
        Assert.Equal(1, _svc.CalculateLevel(0));
    }

    // 10 линий → уровень 2
    [Fact]
    public void CalculateLevel_TenLines_ReturnsLevel2()
    {
        Assert.Equal(2, _svc.CalculateLevel(10));
    }

    // Каждые 10 линий — новый уровень
    [Theory]
    [InlineData(20, 3)]
    [InlineData(30, 4)]
    [InlineData(100, 11)]
    public void CalculateLevel_EveryTenLines_IncrementsLevel(int lines, int expected)
    {
        Assert.Equal(expected, _svc.CalculateLevel(lines));
    }

    // На уровне 1 интервал 900 мс
    [Fact]
    public void CalculateDropInterval_Level1_Returns900()
    {
        Assert.Equal(900, _svc.CalculateDropInterval(1));
    }

    // Минимальный интервал — 80 мс
    [Fact]
    public void CalculateDropInterval_VeryHighLevel_ClampsTo80()
    {
        Assert.Equal(80, _svc.CalculateDropInterval(1000));
    }

    // С ростом уровня интервал уменьшается
    [Fact]
    public void CalculateDropInterval_HigherLevel_SmallerInterval()
    {
        Assert.True(_svc.CalculateDropInterval(2) < _svc.CalculateDropInterval(1));
    }
}
