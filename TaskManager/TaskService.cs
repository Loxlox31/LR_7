using System.Collections.Generic;

namespace TaskManager;

public class TaskService
{
    private List<TaskItem> tasks = new List<TaskItem>();

    public void AddTask(string name)
{
    TaskItem task = new TaskItem();

    task.Id = tasks.Count + 1;
    task.Name = name;
    task.IsCompleted = false;

    tasks.Add(task);
}
}