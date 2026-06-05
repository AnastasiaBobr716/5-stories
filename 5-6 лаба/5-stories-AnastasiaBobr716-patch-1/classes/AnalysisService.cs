using System;
using System.Linq;
using tetris.Models;

namespace tetris.Services;

public sealed record BoardAnalysis(
    int AggregateHeight,
    int Holes,
    int Bumpiness,
    int[] ColumnHeights,
    string RiskLevel,
    int ScorePotential);

public sealed class AnalysisService
{
    public BoardAnalysis Analyze(Board board)
    {
        var heights = new int[Board.Cols];
        var holes = 0;

        for (int c = 0; c < Board.Cols; c++)
        {
            bool seenBlock = false;
            for (int r = 0; r < Board.Rows; r++)
            {
                if (board.Cells[r, c] != null)
                {
                    if (!seenBlock)
                    {
                        seenBlock = true;
                        heights[c] = Board.Rows - r;
                    }
                }
                else if (seenBlock)
                {
                    holes++;
                }
            }
        }

        int bumpiness = 0;
        for (int c = 0; c < Board.Cols - 1; c++)
            bumpiness += Math.Abs(heights[c] - heights[c + 1]);

        int aggregateHeight = heights.Sum();
        var scorePotential = Math.Max(0, 100 - holes * 15 - aggregateHeight * 2 - bumpiness * 3);
        var riskLevel = GetRiskLevel(aggregateHeight, holes, bumpiness);

        return new BoardAnalysis(
            AggregateHeight: aggregateHeight,
            Holes: holes,
            Bumpiness: bumpiness,
            ColumnHeights: heights,
            RiskLevel: riskLevel,
            ScorePotential: scorePotential);
    }

    private static string GetRiskLevel(int aggregateHeight, int holes, int bumpiness)
    {
        var riskScore = aggregateHeight + holes * 4 + bumpiness * 2;
        return riskScore switch
        {
            <= 40 => "LOW",
            <= 70 => "MEDIUM",
            _ => "HIGH",
        };
    }
}
