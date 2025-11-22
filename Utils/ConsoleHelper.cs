using System.Globalization;
using TaskListApp.Models;

namespace TaskListApp.Utils;

public static class ConsoleHelper
{
  public static string ReadNonEmptyLine(string prompt)
  {
    string? input;
    do
    {
      Console.Write(prompt);
      input = Console.ReadLine();
    } while (string.IsNullOrWhiteSpace(input));
    return input.Trim();
  }

  public static DateTime ReadDate(string prompt)
  {
    string? input;
    DateTime date;
    string[] formats = { "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy", "d/M/yyyy", "M/d/yyyy" };

    while (true)
    {
      Console.Write(prompt);
      input = Console.ReadLine();

      if (!string.IsNullOrWhiteSpace(input) &&
          DateTime.TryParseExact(input.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
      {
        return date;
      }

      Console.WriteLine("Invalid date. Try formats: yyyy-MM-dd or dd/MM/yyyy.");
    }
  }

  public static void WriteTask(TaskItem t)
  {
    if (t.IsCompleted)
      Console.ForegroundColor = ConsoleColor.Green;
    else
      Console.ForegroundColor = ConsoleColor.Yellow;

    Console.WriteLine($"[{t.Id}] {(t.IsCompleted ? "[X]" : "[ ]")} {t.Name}  Due: {t.DueDate:yyyy-MM-dd}");
    Console.ResetColor();
  }

  public static int ReadInt(string prompt)
  {
    while (true)
    {
      Console.Write(prompt);
      var input = Console.ReadLine();
      if (int.TryParse(input, out int value))
        return value;

      Console.WriteLine("Invalid number.");
    }
  }
}
