using System;

namespace tetris.Strategies;

// Паттерн Strategy: эта конкретная стратегия поворота выполняет поворот по часовой стрелке.
// Вместо неё можно использовать другую реализацию IRotationStrategy, не меняя GameService или HintService.
public class ClockwiseRotationStrategy : IRotationStrategy
{
    public bool[,] Rotate(bool[,] shape)
    {
        if (IsOShape(shape))
            return (bool[,])shape.Clone();

        var result = new bool[4, 4];
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
                result[c, 3 - r] = shape[r, c];
        return result;
    }

    private static bool IsOShape(bool[,] shape)
    {
        int count = 0;
        int minRow = 4, maxRow = -1, minCol = 4, maxCol = -1;

        for (int r = 0; r < 4; r++)
        for (int c = 0; c < 4; c++)
            if (shape[r, c])
            {
                count++;
                minRow = Math.Min(minRow, r);
                maxRow = Math.Max(maxRow, r);
                minCol = Math.Min(minCol, c);
                maxCol = Math.Max(maxCol, c);
            }

        return count == 4 && maxRow - minRow == 1 && maxCol - minCol == 1;
    }
}