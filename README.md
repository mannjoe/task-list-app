# TaskListApp

A minimal **command-line task list application** written in C# using .NET.
The app provides a simple in-memory service for managing tasks, including adding, viewing, marking complete, deleting, and sorting by completion status and due date.

Language: C# (.NET)
Target: .NET SDK 6.0 or later

![App Screenshot](image.png)

---

## Prerequisites

* .NET SDK (6.0 or later) installed: [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)

---

## Building & Running

From the repository root:

1. Restore and build the project:

```bash
dotnet build
```

2. Run the application:

```bash
dotnet run
```

---

## How it Works

* **TaskItem Model**: Represents a task with properties:

  * `Id` (unique identifier)
  * `Name` (task description)
  * `DueDate` (deadline for the task)
  * `IsCompleted` (completion status)
* **TaskService**: Maintains an in-memory list of tasks and provides operations to:

  * Add new tasks
  * View tasks (sorted first by completion status, then by due date)
  * Mark tasks as completed
  * Delete tasks
* **Data Persistence**: All tasks are stored in memory only; data is lost when the application stops.

---

## Project Layout (Simplified)

* `Controllers/TaskController.cs` - Coordinates user input with TaskService operations
* `Services/TaskService.cs` - Implements task management logic
* `Models/TaskItem.cs` - Defines the Task model (`Id`, `Name`, `DueDate`, `IsCompleted`)
* `Utils/ConsoleHelper.cs` - Helper functions to display tasks and apply color coding
* `Program.cs` - Application entry point

---

## Viewing Tasks & Color Legend

Tasks are displayed in the console **sorted by completion status (pending first), then by due date (earliest first)**. Color coding is applied as follows:

* **Yellow** = Pending tasks
* **Green** = Completed tasks

---

## ✅ Test Scenarios (All Tests Passed)

| Test Case ID | Scenario                                     | Steps Performed                                                    | Expected Result                                                               | Actual Result                      | Status   |
| ------------ | -------------------------------------------- | ------------------------------------------------------------------ | ----------------------------------------------------------------------------- | ---------------------------------- | -------- |
| TC-001       | Add a new task with valid inputs             | Entered a valid task name and due date                             | Task is added to the task list                                                | Task added successfully            | ✔ Passed |
| TC-002       | Add a task with an invalid date format       | Entered an invalid date (e.g., `32/99/2025`)                       | System rejects the input and prompts again                                    | Error displayed, input re-prompted | ✔ Passed |
| TC-003       | Add a task with an empty task name           | Pressed Enter without entering a name                              | System prompts again for task name                                            | Reprompt occurred correctly        | ✔ Passed |
| TC-004       | View tasks when tasks exist                  | Added tasks and selected "View Tasks"                              | All tasks displayed with name, due date, and status                           | Tasks displayed correctly          | ✔ Passed |
| TC-005       | View tasks when no tasks exist               | Viewed tasks with an empty list                                    | System displays “Task not found.”                                             | Correct message displayed          | ✔ Passed |
| TC-006       | Mark a task as completed (valid index)       | Added tasks → selected a valid task index                          | Task status updates to completed                                              | Task marked as completed           | ✔ Passed |
| TC-007       | Mark a task as completed (invalid index)     | Entered a number outside the list range                            | System shows an error message                                                 | Error displayed as expected        | ✔ Passed |
| TC-008       | In-memory persistence during runtime         | Added tasks and performed multiple actions                         | Tasks persist until application exit                                          | Tasks remained during runtime      | ✔ Passed |
| TC-009       | Handle non-numeric menu selection            | Entered letters instead of a number                                | System shows an error and redisplays menu                                     | Input handled gracefully           | ✔ Passed |
| TC-010       | Delete a task                                | Added tasks → selected delete option                               | Task removed from the list                                                    | Task deleted successfully          | ✔ Passed |
| TC-011       | Sort tasks by completion status and due date | Added tasks with varying due dates and completion status           | Tasks are sorted first by completion status (pending first), then by due date | Sorting applied correctly          | ✔ Passed |
| TC-012       | Filter tasks by completion status            | Marked some tasks completed → applied filter for completed/pending | Only tasks matching filter are displayed                                      | Filter worked correctly            | ✔ Passed |
| TC-013       | Display color-coded tasks                    | Viewed list with pending and completed tasks                       | Pending tasks in red, completed tasks in green                                | Colors displayed correctly         | ✔ Passed |
| TC-014       | Application exit behavior                    | Selected the “Exit” option                                         | Program terminates cleanly                                                    | Exited without errors              | ✔ Passed |
