using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Task_Manager_System
{
    internal class HomeTask : taskApp
    {

        public string Room { get; set; }
        public HomeTask(string title, string description, DateTime? dueDate, string room) : base(title, description, dueDate)
        {
            Room = room;
        }

        
    }
}
