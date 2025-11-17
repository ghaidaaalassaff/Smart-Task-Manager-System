using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Task_Manager_System
{
    public enum TaskStatus 
    {
        Pending,
        InProgress,
        done
    }
    internal class taskApp 
    {
        public int nextId = 1;
        public int ID;
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskStatus Status { get; set; }
        public DateTime? DueDate { get; set; }

        public List<taskApp>tasks = new List<taskApp>();
        public taskApp(string title, string description, DateTime? dueDate)
        {
            if (string.IsNullOrWhiteSpace(title))
                Console.WriteLine("Invalid title: Title cannot be empty.");

            ID = nextId++;
            Title = title;
            Description = description;
            SetDueDate(dueDate);
        }

        private void SetDueDate(DateTime? dueDate)
        {
            if (dueDate.HasValue && dueDate.Value < DateTime.Now)
            {
                Console.WriteLine("Due date cannot be in the past.");
                DueDate = null;
            }
            else
            {
                DueDate = dueDate;
            }
        }
        public void MarkAsDone()
        {
            if (Status == TaskStatus.done)
            {
                Console.WriteLine(" already Done.");
                return;
            }
            Status = TaskStatus.done;
        }


        public override string ToString()
        {
            string due = DueDate.HasValue
                ? DueDate.Value.ToString("dd – MM - yyyy")
                : "None";

            return $"[ID:{ID}] {Title} | Due: {due} | Status: {Status}";
        }

        public List<taskApp> GetAllTasks(string userName)
        {
            return tasks;
        }

    }
}
