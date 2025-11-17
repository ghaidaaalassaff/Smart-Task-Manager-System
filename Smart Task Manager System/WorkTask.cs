using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Task_Manager_System
{
    internal class WorkTask : taskApp
    {
        public string Company { get; }

        public WorkTask(string title, string desc, DateTime? due, string company)
            : base(title, desc, due)
        {
            Company = company;
        }
    }
}
