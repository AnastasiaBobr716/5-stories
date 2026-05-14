using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using tetris.Models;

namespace tetris.Services;

public enum GameMode
{
    Normal,
    Training
}

public sealed class TrainingTask
{
    public string Name { get; set; } = string.Empty;
    public GameState InitialState { get; set; } = new();
    public string Description { get; set; } = string.Empty;
    public int Difficulty { get; set; }
}

public sealed class TrainingService
{
    private readonly List<TrainingTask> _tasks = new();
    public IReadOnlyList<TrainingTask> Tasks => _tasks.AsReadOnly();
    public TrainingTask? CurrentTask { get; private set; }

    public void LoadTasks(string path)
    {
        if (!File.Exists(path)) return;
        var json = File.ReadAllText(path);
        var tasks = JsonSerializer.Deserialize<List<TrainingTask>>(json);
        if (tasks != null)
        {
            _tasks.Clear();
            _tasks.AddRange(tasks);
        }
    }

    public void StartTask(int index)
    {
        if (index < 0 || index >= _tasks.Count) return;
        CurrentTask = _tasks[index];
    }

    public TrainingTask? GetNextTask()
    {
        if (_tasks.Count == 0) return null;
        var index = new Random().Next(_tasks.Count);
        CurrentTask = _tasks[index];
        return CurrentTask;
    }
}
