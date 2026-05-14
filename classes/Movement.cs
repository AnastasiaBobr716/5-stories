using tetris.Services;
using  tetris.Interfaces;

namespace tetris.Commands;

// Паттерн Command: каждое действие движения представлено отдельным объектом команды.
// ViewModel вызывает Execute() на этих командах, чтобы отделить обработку ввода от логики игры.
public class MoveLeftCommand : IGameCommand
{
    private readonly IGameService _gameService;
    public MoveLeftCommand(IGameService gameService) => _gameService = gameService;
    public void Execute() => _gameService.MoveLeft();
}

public class MoveRightCommand : IGameCommand
{
    private readonly IGameService _gameService;
    public MoveRightCommand(IGameService gameService) => _gameService = gameService;
    public void Execute() => _gameService.MoveRight();
}

public class MoveDownCommand : IGameCommand
{
    private readonly IGameService _gameService;
    public MoveDownCommand(IGameService gameService) => _gameService = gameService;
    public void Execute() => _gameService.MoveDown();
}

public class HardDropCommand : IGameCommand
{
    private readonly IGameService _gameService;
    public HardDropCommand(IGameService gameService) => _gameService = gameService;
    public void Execute() => _gameService.HardDrop();
}

public class RotateCommand : IGameCommand
{
    private readonly IGameService _gameService;
    public RotateCommand(IGameService gameService) => _gameService = gameService;
    public void Execute() => _gameService.Rotate();
}