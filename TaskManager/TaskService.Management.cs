namespace TaskManager;
public partial class TaskService
{
public bool DeleteTask(int id)
{
    for (int i = 0; i < tasks.Count; i++)
    {
        if (tasks[i].Id == id)
        {
            tasks.RemoveAt(i);
            return true;
        }
    }

    return false;
}
    public bool ChangeStatus(int id)
{
    for (int i = 0; i < tasks.Count; i++)
    {
        if (tasks[i].Id == id)
        {
            tasks[i].IsCompleted = !tasks[i].IsCompleted;
            return true;
        }
    }

    return false;
}
}