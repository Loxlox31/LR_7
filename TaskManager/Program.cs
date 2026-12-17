
using System;
using TaskManager;

class Program
{
    static void Main()
    {
        TaskService service = new TaskService();

        while (true)
        {
            Console.WriteLine("\n=== МЕНЕДЖЕР ЗАДАЧ ===");
            Console.WriteLine("1. Добавить задачу");
            Console.WriteLine("2. Показать задачи");
            Console.WriteLine("3. Удалить задачу");
            Console.WriteLine("4. Изменить статус");
            Console.WriteLine("0. Выход");

            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Введите название задачи: ");
                string name = Console.ReadLine();

                if (service.AddTask(name))
                    Console.WriteLine("Задача добавлена!");
                else
                    Console.WriteLine("Название не может быть пустым!");
            }
            else if (choice == "2")
            {
                var tasks = service.GetTasks();

                foreach (var task in tasks)
                {
                    string status = task.IsCompleted ? "Выполнена" : "Не выполнена";
                    Console.WriteLine(task.Id + ". " + task.Name + " - " + status);
                }
            }
            else if (choice == "3")
            {
                Console.Write("Введите ID задачи: ");
                int id = int.Parse(Console.ReadLine());

                if (service.DeleteTask(id))
                    Console.WriteLine("Задача удалена!");
                else
                    Console.WriteLine("Задача не найдена!");
            }
            else if (choice == "4")
            {
                Console.Write("Введите ID задачи: ");
                int id = int.Parse(Console.ReadLine());

                if (service.ChangeStatus(id))
                    Console.WriteLine("Статус изменён!");
                else
                    Console.WriteLine("Задача не найдена!");
            }
            else if (choice == "0")
            {
                break;
            }
            else
            {
                Console.WriteLine("Неверный выбор!");
            }
        }
    }
}
