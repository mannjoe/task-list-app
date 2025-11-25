using System;
using System.Collections.Generic;
using System.Linq;
using TaskListApp.Models;

namespace TaskListApp.Services
{
    public class TaskService
    {
        private readonly List<TaskItem> tasks = new();
        private int nextId = 1;

        public TaskItem AddTask(string name, DateTime dueDate)
        {
            var task = new TaskItem
            {
                Id = nextId++,
                Name = name,
                DueDate = dueDate,
                IsCompleted = false
            };
            tasks.Add(task);
            return task;
        }
        public IReadOnlyList<TaskItem> GetAll()
        {
            return tasks;
        }
        public bool MarkCompleted(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return false;
            task.IsCompleted = true;
            return true;
        }
        public bool Delete(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return false;
            tasks.Remove(task);
            return true;
        }
        public IEnumerable<TaskItem> GetPending()
        {
            return tasks.Where(t => !t.IsCompleted);
        }
        public IEnumerable<TaskItem> GetCompleted()
        {
            return tasks.Where(t => t.IsCompleted);
        }

        public IEnumerable<TaskItem> GetSortedByDueDate()
        {
            return tasks.OrderBy(t => t.DueDate);
        }
    }

}