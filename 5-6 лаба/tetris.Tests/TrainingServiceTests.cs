using System.IO;
using System.Text.Json;
using tetris.Services;
using Xunit;

namespace tetris.Tests;

public class TrainingServiceTests : IAsyncDisposable
{
    private readonly string _tempFile = Path.Combine(
        Path.GetTempPath(),
        $"tetris_training_{Guid.NewGuid()}.json");

    // Список задач изначально пуст
    [Fact]
    public void Tasks_InitiallyEmpty()
    {
        Assert.Empty(new TrainingService().Tasks);
    }

    // GetNextTask на пустом списке → null
    [Fact]
    public void GetNextTask_EmptyList_ReturnsNull()
    {
        Assert.Null(new TrainingService().GetNextTask());
    }

    // StartTask с неверным индексом не бросает исключение
    [Fact]
    public void StartTask_OutOfRange_DoesNotThrow()
    {
        var svc = new TrainingService();
        svc.StartTask(-1);
        svc.StartTask(99);
        Assert.Null(svc.CurrentTask);
    }

    // Файл не существует → LoadTasksAsync тихо завершается
    [Fact]
    public async Task LoadTasksAsync_WhenFileNotExists_DoesNotThrow()
    {
        await new TrainingService().LoadTasksAsync("no_file_xyz.json");
    }

    // Корректный JSON → задачи загружены
    [Fact]
    public async Task LoadTasksAsync_ValidJson_LoadsTasks()
    {
        var tasks = new[]
        {
            new { Name = "T1", Description = "D1", Difficulty = 1,
                  InitialState = new { Score=0, Level=1, LinesCleared=0,
                                       IsGameOver=false, IsPaused=false } },
            new { Name = "T2", Description = "D2", Difficulty = 2,
                  InitialState = new { Score=0, Level=1, LinesCleared=0,
                                       IsGameOver=false, IsPaused=false } }
        };
        await File.WriteAllTextAsync(_tempFile, JsonSerializer.Serialize(tasks));

        var svc = new TrainingService();
        await svc.LoadTasksAsync(_tempFile);

        Assert.Equal(2, svc.Tasks.Count);
        Assert.Equal("T1", svc.Tasks[0].Name);
        Assert.Equal("T2", svc.Tasks[1].Name);
    }

    // После загрузки GetNextTask не null
    [Fact]
    public async Task LoadTasksAsync_AfterLoad_GetNextTaskReturnsTask()
    {
        var tasks = new[]
        {
            new { Name = "T1", Description = "", Difficulty = 1,
                  InitialState = new { Score=0, Level=1, LinesCleared=0,
                                       IsGameOver=false, IsPaused=false } }
        };
        await File.WriteAllTextAsync(_tempFile, JsonSerializer.Serialize(tasks));

        var svc = new TrainingService();
        await svc.LoadTasksAsync(_tempFile);

        Assert.NotNull(svc.GetNextTask());
    }

    // Второй вызов LoadTasksAsync заменяет старый список
    [Fact]
    public async Task LoadTasksAsync_CalledTwice_ReplacesOldTasks()
    {
        var oneTask = new[]
        {
            new { Name="A", Description="", Difficulty=1,
                  InitialState=new{Score=0,Level=1,LinesCleared=0,IsGameOver=false,IsPaused=false} }
        };
        var twoTasks = new[]
        {
            new { Name="B", Description="", Difficulty=1,
                  InitialState=new{Score=0,Level=1,LinesCleared=0,IsGameOver=false,IsPaused=false} },
            new { Name="C", Description="", Difficulty=2,
                  InitialState=new{Score=0,Level=1,LinesCleared=0,IsGameOver=false,IsPaused=false} }
        };

        var svc = new TrainingService();
        await File.WriteAllTextAsync(_tempFile, JsonSerializer.Serialize(oneTask));
        await svc.LoadTasksAsync(_tempFile);
        Assert.Single(svc.Tasks);

        await File.WriteAllTextAsync(_tempFile, JsonSerializer.Serialize(twoTasks));
        await svc.LoadTasksAsync(_tempFile);
        Assert.Equal(2, svc.Tasks.Count);
    }

    // Save → Load roundtrip: данные не искажаются
    [Fact]
    public async Task SaveAndLoad_RoundTrip_PreservesData()
    {
        var svc = new TrainingService();
        var source = new List<TrainingTask>
        {
            new TrainingTask { Name = "RoundTrip", Description = "Test", Difficulty = 5 }
        };
        await File.WriteAllTextAsync(_tempFile, JsonSerializer.Serialize(source));
        await svc.LoadTasksAsync(_tempFile);

        Assert.Single(svc.Tasks);
        Assert.Equal("RoundTrip", svc.Tasks[0].Name);
        Assert.Equal(5,           svc.Tasks[0].Difficulty);
    }

    public async ValueTask DisposeAsync()
    {
        if (File.Exists(_tempFile))
            await Task.Run(() => File.Delete(_tempFile));
    }
}
