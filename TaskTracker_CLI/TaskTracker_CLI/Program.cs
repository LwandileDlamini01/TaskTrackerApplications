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
            //Declare needed variables
            bool isValid = false;
            int menuOption;

            //Display Header
            Console.Write("".PadRight(25, '='));
            Console.Write("  task tracker  ".ToUpper());
            Console.Write("".PadRight(25, '='));
            Console.WriteLine("\n");

            //Ask user to enter path to the file to save/read task
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("Enter file name and extension [stored in bin\\debug folder]: ");
            Console.ResetColor();
            string filePath = Console.ReadLine();

            //Display menu options and Allow user to enter their option 
            Console.WriteLine("\t\t\nMENU:\n\n" +
                              "1. Add Task.\n" +
                              "2. Update Task Status [Done/ In Progress].\n" +
                              "3. Delete Task.\n" +
                              "4. List All Tasks.\n" +
                              "5. List All DONE Tasks.\n" +
                              "6. List All INCOMPLETE Tasks.\n" +
                              "7. List All IN PROGRESS Tasks.\n" +
                              "8. Exit\n");
            //Repeated ask user to enter an option until a valid integer, which is between the given range is entered
            do
            {
                Console.Write("Option: ");
                if (int.TryParse(Console.ReadLine(), out menuOption) && menuOption >= 1 && menuOption <= 8)
                {
                    isValid = true;
                }
            }
            while (!isValid);
            

            //Switch statement based on the user's menu option
            switch (menuOption)
            {
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    break;
                case 4:
                    break;
                case 5:
                    break;
                case 6:
                    break;
                case 7:
                    break;
                case 8:
                    break;
                default:
                    break;
            }

            //Wait and Close 
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
        //Main

        static void AddTask()
        {

        }

        static void UpdateTaskStatus()
        {

        }

        static void DeleteTask()
        {

        }

        static void ViewListOfAllTasks()
        {

        }

        static void ViewListOfAllDoneTasks()
        {

        }

        static void ViewListOfAllIncompleteTasks()
        {
            
        }

        static void ViewListOfAllInProgressTasks()
        {

        }
    }
}
