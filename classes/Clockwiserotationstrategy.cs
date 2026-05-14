namespace tetris.Strategies;

// Паттерн Strategy: эта конкретная стратегия поворота выполняет поворот по часовой стрелке.
// Вместо неё можно использовать другую реализацию IRotationStrategy, не меняя GameService или HintService.
public class ClockwiseRotationStrategy : IRotationStrategy
{
    public bool[,] Rotate(bool[,] shape)
    {
        var result = new bool[4, 4];
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
                result[c, 3 - r] = shape[r, c];
        return result;
    }
}