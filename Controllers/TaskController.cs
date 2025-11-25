using TaskListApp.Services;
using TaskListApp.Utils;

namespace TaskListApp.Controllers;

public class TaskController
{
    private readonly TaskService service = new();

    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Task List Application");
            Console.WriteLine("1) Add Task");
            Console.WriteLine("2) View All Tasks");
            Console.WriteLine("3) Mark Task as Completed");
            Console.WriteLine("4) Delete Task");
            Console.WriteLine("5) Exit");
            Console.Write("Select an option: ");

            var choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "5") break;

            switch (choice)
            {
                case "1":
                    AddTask();
                    break;
                case "2":
                    ViewTasks();
                    break;
                case "3":
                    MarkCompleted();
                    break;
                case "4":
                    DeleteTask();
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private void AddTask()
    {
        var name = ConsoleHelper.ReadNonEmptyLine("Task name: ");
        var due = ConsoleHelper.ReadDate("Due date (yyyy-MM-dd or dd/MM/yyyy): ");
        service.AddTask(name, due);
        Console.WriteLine("Task added.");
    }

    private void ViewTasks()
    {
        var tasks = service.GetSortedByCompletionThenDueDate();
        if (!tasks.Any())
        {
            Console.WriteLine("No tasks available.");
            return;
        }

        foreach (var t in tasks)
            ConsoleHelper.WriteTask(t);
    }

    private void MarkCompleted()
    {
        var id = ConsoleHelper.ReadInt("Enter task ID to mark complete: ");
        if (service.MarkCompleted(id))
            Console.WriteLine("Task marked as completed.");
        else
            Console.WriteLine("Task not found.");
    }

    private void DeleteTask()
    {
        var id = ConsoleHelper.ReadInt("Enter task ID to delete: ");
        if (service.Delete(id))
            Console.WriteLine("Task deleted.");
        else
            Console.WriteLine("Task not found.");
    }
}
