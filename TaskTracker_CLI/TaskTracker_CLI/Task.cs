using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTracker_CLI
{
    class Task
    {
        //Properties
        public string ActivityName { get; set; }
        public string TaskStatus { get; set; }

        //Constructor
        public Task(string activityName, string taskStatus = "Not Started")
        {
            ActivityName = activityName;
            TaskStatus = taskStatus;
        }

        //Methods
        public string UpdateTaskStatus(string newStatus)
        {
            //Task staus is done, remove it from list
            if (newStatus == "DONE")
            {

            }

            return (newStatus);
        }
    }
}
