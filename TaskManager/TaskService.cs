using System.Collections.Generic;

namespace TaskManager;

public partial class TaskService
{
    private List<TaskItem> tasks = new List<TaskItem>();

    public bool AddTask(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        TaskItem task = new TaskItem();

        task.Id = tasks.Count + 1;
        task.Name = name;
        task.IsCompleted = false;

        tasks.Add(task);

        return true;
    }
	public List<TaskItem> GetTasks()
	{
    		return tasks;
	}
}