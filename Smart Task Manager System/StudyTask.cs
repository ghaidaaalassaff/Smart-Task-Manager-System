using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Task_Manager_System
{
    internal class StudyTask : taskApp
    {
        public string Subject { get; }

        public StudyTask(string title, string desc, DateTime? due, string subject)
            : base(title, desc, due)
        {
            Subject = subject;
        }
    }
}
