using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTracker_CLI
{
    class Program
    {
        static void Main(string[] args)
        {
            //Display Header
            Console.Write("".PadRight(25, '='));
            Console.Write("  task tracker  ".ToUpper());
            Console.Write("".PadRight(25, '='));
            Console.WriteLine("\n");

            //Display menu options 
            Console.WriteLine("\t\tMENU:\n\n" +
                              "1. Add Task.\n" +
                              "2. Update Task Status [Done/ In Progress].\n" +
                              "3. Delete Task.\n" +
                              "4. List All Tasks.\n" +
                              "5. List All DONE Tasks.\n" +
                              "6. List All INCOMPLETE Tasks.\n" +
                              "7. List All IN PROGRESS Tasks.");

            //Wait and Close 
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
