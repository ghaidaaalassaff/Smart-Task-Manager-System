using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Task_Manager_System
{
    internal class User
    {
        private static int _nextId = 1;

        public int Id { get; private set; }
        public string? Name { get; private set; }
        public string? Email { get; private set; }
        public List<taskApp> Tasks { get; } = new List<taskApp>();
        

        public User(string name, string email)
        {
            if (name?.Length < 3)
            {
                Console.WriteLine("invalid name");
            }

            if (!email?.Contains("@") == true || !email?.Contains(".") == true)
            {
                Console.WriteLine("invalid email");
            }
                

            Id = _nextId++;
            Name = name;
            Email = email;
        }
        public void AddUserTask(taskApp task)
        {
            if (task == null) return;

            Tasks.Add(task);
            Console.WriteLine("Task added successfully with Pending status!");
        }
        public void RemoveUserTask(int taskId)
        {
            var task = Tasks.FirstOrDefault(t => t.ID == taskId);
            if (task != null)
                Tasks.Remove(task);
            else 
                Console.WriteLine("Task not found.");
        }
        public List<taskApp> GetAllTasks()
        {
            return Tasks;  
        }
        public List<taskApp> ActiveUserTasks => Tasks.Where(t => t.Status != TaskStatus.done).ToList();


    }
}
