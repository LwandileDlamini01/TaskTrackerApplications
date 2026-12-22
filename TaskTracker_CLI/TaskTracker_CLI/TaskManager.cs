using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTracker_CLI
{
    static class TaskManager
    {
        //Property
        private static List<Task> tasks = new List<Task>();

        //Methods
        public static List<Task> GetListOfTasks()
        {
            return (tasks);
        }
        public static void AddTaskToList(Task task)
        {
            tasks.Add(task);
        }
        public static void RemoveTaskFromList(Task task)
        {
            tasks.Remove(task);
        }
    }
}
